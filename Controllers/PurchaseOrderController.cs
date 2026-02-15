using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestfulAPI_WMS.Data;
using RestfulAPI_WMS.Models;
using RestfulAPI_WMS.Models.DTOs.PurchaseOrder;
using RestfulAPI_WMS.Services; 

namespace RestfulAPI_WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderController(ApplicationDBContext db, IMapper mapper, IStockService stockService) : ControllerBase
    {
        private readonly ApplicationDBContext _db = db;
        private readonly IMapper _mapper = mapper;
        private readonly IStockService _stockService = stockService;

        public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var purchaseOrders = await _db.PurchaseOrders
                .AsNoTracking()               
                .IgnoreQueryFilters()         
                .Include(p => p.Product)      
                .Where(p => p.Product != null) 
                .OrderByDescending(p => p.Date) 
                .Skip((page - 1) * pageSize)  
                .Take(pageSize)               
                .ToListAsync();              

            var response = _mapper.Map<IEnumerable<PurchaseOrderResponseDto>>(purchaseOrders);

            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PurchaseOrderRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var product = await _db.Products.FindAsync(request.ProductId);
                if (product == null) return NotFound(new { message = "Product ID not found" });

                var newPurchaseOrder = _mapper.Map<PurchaseOrders>(request);

                newPurchaseOrder.UnitPrice = product.PurchasePrice;
                newPurchaseOrder.Total = newPurchaseOrder.UnitPrice * (request.Quantity ?? 0);
                newPurchaseOrder.Date = request.Date ?? DateTime.Now;

                newPurchaseOrder.Status = 0;

                await _db.PurchaseOrders.AddAsync(newPurchaseOrder);
                await _db.SaveChangesAsync();

                newPurchaseOrder.Product = product;
                var response = _mapper.Map<PurchaseOrderResponseDto>(newPurchaseOrder);

                return CreatedAtAction(nameof(GetByID), new { id = newPurchaseOrder.PurchaseId }, response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error: " + ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var purchaseOrder = await _db.PurchaseOrders
                .Include(p => p.Product)
                .IgnoreQueryFilters() 
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PurchaseId == id);
            if (purchaseOrder == null) return NotFound();
            var response = _mapper.Map<PurchaseOrderResponseDto>(purchaseOrder);

            return Ok(response);

        }
        [HttpPatch("{id}/receive")]
        public async Task<IActionResult> ReceiveOrder(int id)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var purchaseOrder = await _db.PurchaseOrders.FindAsync(id);
                if (purchaseOrder == null) return NotFound();

                if (purchaseOrder.Status != 0)
                    return BadRequest(new { message = $"Order status is not Pending. (Current Status: {purchaseOrder.Status})" });

                await _stockService.UpdateStock(
                    purchaseOrder.ProductId,
                    purchaseOrder.Quantity, 
                    1, 
                    purchaseOrder.PurchaseId.ToString()
                );

                purchaseOrder.Status = 1;

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = $"Purchase Order {id} received. Stock updated." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "Error: " + ex.Message });
            }
        }
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var purchaseOrder = await _db.PurchaseOrders.FindAsync(id);
                if (purchaseOrder == null) return NotFound();

                if (purchaseOrder.Status == 2)
                    return BadRequest(new { message = "Order is already cancelled." });

                if (purchaseOrder.Status == 1)
                {
                    var product = await _db.Products
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(p => p.ProductId == purchaseOrder.ProductId);

                    if (product == null) return NotFound(new { message = "Product master data not found." });

                    if (product.Inventory < purchaseOrder.Quantity)
                    {
                        return BadRequest(new { message = "Cannot cancel. Stock insufficient to rollback." });
                    }

                    await _stockService.UpdateStock(
                        purchaseOrder.ProductId,
                        -purchaseOrder.Quantity, 
                        3, 
                        $"CANCEL-PO-{id}"
                    );
                }

                purchaseOrder.Status = 2; 

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = $"Purchase Order {id} has been cancelled." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "Error: " + ex.Message });
            }
        }
    }
}
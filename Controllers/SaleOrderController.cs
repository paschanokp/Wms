using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestfulAPI_WMS.Data;
using RestfulAPI_WMS.Models;
using RestfulAPI_WMS.Models.DTOs.SaleOrder;
using RestfulAPI_WMS.Services;

namespace RestfulAPI_WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleOrdersController(ApplicationDBContext db, IMapper mapper, IStockService stockService) : ControllerBase
    {
        private readonly ApplicationDBContext _db = db;
        private readonly IMapper _mapper = mapper;
        private readonly IStockService _stockService = stockService;

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var orders = await _db.SaleOrders
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Include(x => x.Customer)
                .Include(x => x.SaleOrderDetails)
                .ThenInclude(d => d.Product)
                .Include(x => x.SaleOrderDetails) 
                .OrderByDescending(x => x.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<SaleOrderResponseDto>>(orders);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var order = await _db.SaleOrders
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Include(x => x.Customer)
                .Include(x => x.SaleOrderDetails)
                    .ThenInclude(d => d.Product) 
                .FirstOrDefaultAsync(x => x.SaleId == id);

            if (order == null) return NotFound(new { message = $"Sale Order {id} not found." });

            var response = _mapper.Map<SaleOrderResponseDto>(order);

            return Ok(response);
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var order = await _db.SaleOrders
                    .Include(x => x.SaleOrderDetails)
                    .FirstOrDefaultAsync(x => x.SaleId == id);

                if (order == null) return NotFound(new { message = "Order not found." });

                if (order.Status == 1)
                {
                    return BadRequest(new { message = "Order is already cancelled." });
                }

                foreach (var item in order.SaleOrderDetails)
                {
                    await _stockService.UpdateStock(
                        item.ProductId,
                        item.Quantity, 
                        3,             
                        $"CANCEL-SO-{id}"
                    );
                }

                order.Status = 1;
                order.UpdatedAt = DateTime.Now;

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = $"Sale Order {id} has been cancelled." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "Error: " + ex.Message });
            }
        }   

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaleOrderRequestDto request)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var customer = await _db.Customers.FindAsync(request.CusId);
                if (customer == null) return NotFound("Customer not found.");

                var newOrder = new SaleOrders
                {
                    CusId = request.CusId,
                    Date = request.Date ?? DateTime.Now,
                    SaleOrderDetails = new List<SaleOrderDetails>()
                };

                decimal grandTotal = 0;

                foreach (var itemDto in request.OrderDetails)
                {
                    var product = await _db.Products.FindAsync(itemDto.ProductId);
                    if (product == null) throw new Exception($"Product {itemDto.ProductId} not found.");

                    if (product.Inventory < itemDto.Quantity)
                        throw new Exception($"Product {product.ProductName} out of stock.");

                    await _stockService.UpdateStock(itemDto.ProductId, -itemDto.Quantity, 2, "SALE");

                    var lineTotal = product.SalePrice * itemDto.Quantity;
                    grandTotal += lineTotal;

                    newOrder.SaleOrderDetails.Add(new SaleOrderDetails
                    {
                        ProductId = itemDto.ProductId,
                        Quantity = itemDto.Quantity,
                        Price = product.SalePrice,
                        Total = lineTotal
                    });
                }

                newOrder.Total = grandTotal;

                await _db.SaleOrders.AddAsync(newOrder);
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                var response = _mapper.Map<SaleOrderResponseDto>(newOrder);
                return CreatedAtAction(nameof(GetByID), new { id = newOrder.SaleId }, response);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
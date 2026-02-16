using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestfulAPI_WMS.Data;
using RestfulAPI_WMS.Models;
using RestfulAPI_WMS.Models.DTOs.StockTransaction;

namespace RestfulAPI_WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController(ApplicationDBContext db, IMapper mapper) : ControllerBase
    {
        private readonly ApplicationDBContext _db = db;
        private readonly IMapper _mapper = mapper;

        [HttpGet("history/{productId}")]
        public async Task<IActionResult> GetHistory(string productId)
        {
            var transactions = await _db.StockTransactions
                .AsNoTracking()
                .Include(t => t.Product) 
                .Where(t => t.ProductId == productId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<StockTransactionResponseDto>>(transactions);

            return Ok(response);
        }
        [HttpGet("all-transactions-history")]
        public async Task<IActionResult> GetAllTransactionsHistory()
        {
            var transactions = await _db.StockTransactions
                .AsNoTracking()
                .IgnoreQueryFilters() 
                .Include(t => t.Product)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            if (!transactions.Any())
            {
                return Ok(new { message = "ยังไม่มีข้อมูลประวัติความเคลื่อนไหวในระบบ" });
            }

            var response = _mapper.Map<IEnumerable<StockTransactionResponseDto>>(transactions);

            return Ok(response);
        }

        [HttpPost("adjust")]
        public async Task<IActionResult> AdjustStock([FromBody] StockTransactionRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var product = await _db.Products.FindAsync(request.ProductId);
                if (product == null) return NotFound(new { message = "Product not found" });

                product.Inventory += request.InventoryQty;

                if (product.Inventory < 0)
                    return BadRequest(new { message = "Stock cannot be negative." });

                var newTrans = _mapper.Map<StockTransactions>(request);

                newTrans.TransactionType = 3; 
                newTrans.RefOrder = "ADJ-" + DateTime.Now.Ticks;
                newTrans.BalanceAfter = product.Inventory; 
                newTrans.TransactionDate = DateTime.Now;

                await _db.StockTransactions.AddAsync(newTrans);
                await _db.SaveChangesAsync(); 

                await transaction.CommitAsync();

                return Ok(new { message = "Adjusted successfully", currentStock = product.Inventory });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
using RestfulAPI_WMS.Data;
using RestfulAPI_WMS.Models;

namespace RestfulAPI_WMS.Services
{
    public class StockService(ApplicationDBContext db) : IStockService
    {
        private readonly ApplicationDBContext _db = db;

        public async Task UpdateStock(string productId, int quantity, int transactionType, string refId)
        {
            var product = await _db.Products.FindAsync(productId) ?? throw new Exception($"Product {productId} not found");
            product.Inventory += quantity;

            if (product.Inventory < 0)
            {
                throw new Exception($"Insufficient stock for {productId}. Current: {product.Inventory - quantity}, Request: {quantity}");
            }

            var transaction = new StockTransactions
            {
                ProductId = productId,
                InventoryQty = quantity,
                TransactionType = transactionType, 
                RefOrder = refId,
                BalanceAfter = product.Inventory, 
                TransactionDate = DateTime.Now
            };

            await _db.StockTransactions.AddAsync(transaction);
        }
    }
}

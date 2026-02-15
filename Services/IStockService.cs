namespace RestfulAPI_WMS.Services
{
    public interface IStockService
    {
        Task UpdateStock(string productId, int inventoryQty, int transactionType, string refId);
    }
}

using InventoryModule.interfaces;
using InventoryModule.Models;

namespace InventoryModule.Services
{
    /// <summary>
    /// In-memory mock implementation, used since the test explicitly says
    /// "DB implementation is not required — mock or in-memory representation is fine".
    /// Swappable with the real InventoryApiService via DI with zero changes
    /// to ViewModels — that's the whole point of coding against the interface.
    /// </summary>
    public class MockInventoryApiService : IInventoryApiService
    {
        private readonly List<InventoryItem> _items = new()
        {
            new InventoryItem { ItemId = 1, ItemName = "Steel Bracket 10mm", CurrentQuantity = 120, LastUpdated = DateTime.Now.AddDays(-2) },
            new InventoryItem { ItemId = 2, ItemName = "Hydraulic Valve V200", CurrentQuantity = 45, LastUpdated = DateTime.Now.AddDays(-1) },
            new InventoryItem { ItemId = 3, ItemName = "Aluminum Sheet 2x1m", CurrentQuantity = 8,  LastUpdated = DateTime.Now.AddHours(-6) },
        };

        public Task<Result<List<InventoryItem>>> GetInventoryItemsAsync(CancellationToken ct = default)
        {
            // Simulate network latency
            return Task.FromResult(Result<List<InventoryItem>>.Success(_items.ToList()))
                .ContinueWith(t => t.Result, ct);
        }

        public async Task<Result<InventoryItem>> UpdateQuantityAsync(int itemId, int newQuantity, CancellationToken ct = default)
        {
            await Task.Delay(300, ct); // simulate latency

            var item = _items.FirstOrDefault(i => i.ItemId == itemId);
            if (item is null)
                return Result<InventoryItem>.Failure($"Item {itemId} not found.");

            if (newQuantity < 0)
                return Result<InventoryItem>.Failure("Quantity cannot be negative.");

            item.CurrentQuantity = newQuantity;
            item.LastUpdated = DateTime.Now;

            return Result<InventoryItem>.Success(item);
        }
    }
}

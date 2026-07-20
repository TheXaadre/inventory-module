namespace InventoryModule.Models
{
    /// <summary>
    /// Represents an inventory item as returned by the API.
    /// Kept as a simple DTO/model — no behavior here, since business rules
    /// (e.g. quantity validation) live in the domain/service layer, not the model.
    /// </summary>
    public class InventoryItem
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int CurrentQuantity { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Request payload for updating a quantity. Kept separate from InventoryItem
    /// so the API contract for writes is explicit and doesn't leak the full model.
    /// </summary>
    public class UpdateQuantityRequest
    {
        public int CurrentQuantity { get; set; }
    }
}

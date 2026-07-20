namespace InventoryModule.Models
{
 
    public class InventoryItem
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int CurrentQuantity { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Request payload for updating a quantity. Kept separate from InventoryItem
    /// </summary>
    public class UpdateQuantityRequest
    {
        public int CurrentQuantity { get; set; }
    }
}

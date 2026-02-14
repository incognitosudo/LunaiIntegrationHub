using System.ComponentModel.DataAnnotations;

namespace LunaiIntegrationHub.Models
{
    // # InventoryItemDto = standard JSON shape for inventory
    public class InventoryItemDto
    {
        public int ItemId { get; set; }

        [Required]
        [StringLength(120)]
        public string ItemName { get; set; } = string.Empty;

        // # Quantity must be 0 or greater
        [Range(0, int.MaxValue)]
        public int QuantityOnHand { get; set; }
    }
}

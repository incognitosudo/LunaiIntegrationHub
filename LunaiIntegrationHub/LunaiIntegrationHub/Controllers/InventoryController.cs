using Microsoft.AspNetCore.Mvc;
using LunaiIntegrationHub.Data;
using LunaiIntegrationHub.Models;

namespace LunaiIntegrationHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        // # GET: api/inventory
        [HttpGet]
        public ActionResult<List<InventoryItemDto>> GetAll()
            => Ok(InMemoryStore.Inventory);

        // # POST: api/inventory/adjust
        [HttpPost("adjust")]
        public IActionResult AdjustStock([FromBody] InventoryItemDto dto)
        {
            var item = InMemoryStore.Inventory.FirstOrDefault(i => i.ItemId == dto.ItemId);
            if (item == null) return NotFound(new { message = "Item not found" });

            // # Data integrity: never allow negative inventory
            if (dto.QuantityOnHand < 0) return BadRequest(new { message = "Quantity cannot be negative" });

            item.QuantityOnHand = dto.QuantityOnHand;
            return Ok(item);
        }
    }
}

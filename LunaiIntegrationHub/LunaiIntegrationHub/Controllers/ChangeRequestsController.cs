using Microsoft.AspNetCore.Mvc;
using LunaiIntegrationHub.Data;
using LunaiIntegrationHub.Models;

namespace LunaiIntegrationHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChangeRequestsController : ControllerBase
    {
        // # GET: api/changerequests
        [HttpGet]
        public ActionResult<List<ChangeRequestDto>> GetAll()
            => Ok(InMemoryStore.ChangeRequests);

        // # POST: api/changerequests
        [HttpPost]
        public ActionResult<ChangeRequestDto> Create(ChangeRequestDto dto)
        {
            dto.ChangeRequestId = InMemoryStore.ChangeRequests.Count == 0
                ? 1
                : InMemoryStore.ChangeRequests.Max(c => c.ChangeRequestId) + 1;

            dto.AuditTrail.Add($"[{DateTime.UtcNow:o}] Created | Status={dto.Status} | Priority={dto.Priority}");
            InMemoryStore.ChangeRequests.Add(dto);

            return Ok(dto);
        }

        // # PUT: api/changerequests/{id}/status
        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] string newStatus)
        {
            var cr = InMemoryStore.ChangeRequests.FirstOrDefault(c => c.ChangeRequestId == id);
            if (cr == null) return NotFound(new { message = "Change request not found" });

            // # Simple workflow guard (validation-like rule)
            var allowed = new[] { "Open", "In-Review", "Approved", "Rejected", "Implemented" };
            if (!allowed.Contains(newStatus))
                return BadRequest(new { message = "Invalid status" });

            cr.Status = newStatus;
            cr.AuditTrail.Add($"[{DateTime.UtcNow:o}] Status changed to {newStatus}");
            return Ok(cr);
        }
    }
}

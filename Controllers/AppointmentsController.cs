using Microsoft.AspNetCore.Mvc;
using LunaiIntegrationHub.Data;
using LunaiIntegrationHub.Models;

namespace LunaiIntegrationHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        // # GET: api/appointments
        [HttpGet]
        public ActionResult<List<AppointmentDto>> GetAll()
            => Ok(InMemoryStore.Appointments);

        // # POST: api/appointments
        [HttpPost]
        public ActionResult<AppointmentDto> Create(AppointmentDto dto)
        {
            // # Model validation happens automatically due to [ApiController]
            dto.AppointmentId = InMemoryStore.Appointments.Max(a => a.AppointmentId) + 1;
            InMemoryStore.Appointments.Add(dto);

            return CreatedAtAction(nameof(GetAll), new { id = dto.AppointmentId }, dto);
        }
    }
}

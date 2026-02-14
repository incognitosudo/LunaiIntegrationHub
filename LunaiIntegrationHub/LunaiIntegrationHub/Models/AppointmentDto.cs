using System.ComponentModel.DataAnnotations;

namespace LunaiIntegrationHub.Models
{
    // # AppointmentDto = standard JSON shape for an appointment record
    public class AppointmentDto
    {
        // # Unique ID for the appointment
        public int AppointmentId { get; set; }

        // # Patient name required (basic data integrity rule)
        [Required]
        [StringLength(100)]
        public string PatientName { get; set; } = string.Empty;

        // # Date required
        [Required]
        public DateTime AppointmentDate { get; set; }

        // # Status required (Completed / No-Show / Cancelled)
        [Required]
        [RegularExpression("Completed|No-Show|Cancelled")]
        public string Status { get; set; } = "Completed";
    }
}

using System.ComponentModel.DataAnnotations;

namespace LunaiIntegrationHub.Models
{
    // # ChangeRequestDto = "ticket" record (Jira-style)
    public class ChangeRequestDto
    {
        public int ChangeRequestId { get; set; }

        // # What system area is being changed (Appointment, Inventory, Integration)
        [Required]
        [RegularExpression("Appointment|Inventory|Integration")]
        public string Category { get; set; } = "Integration";

        // # Summary required
        [Required]
        [StringLength(140)]
        public string Summary { get; set; } = string.Empty;

        // # Priority required (Low/Medium/High)
        [Required]
        [RegularExpression("Low|Medium|High")]
        public string Priority { get; set; } = "Medium";

        // # Status required (Open, In-Review, Approved, Rejected, Implemented)
        [Required]
        [RegularExpression("Open|In-Review|Approved|Rejected|Implemented")]
        public string Status { get; set; } = "Open";

        // # Audit notes (who/what/when) - simple log
        public List<string> AuditTrail { get; set; } = new();

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }
}

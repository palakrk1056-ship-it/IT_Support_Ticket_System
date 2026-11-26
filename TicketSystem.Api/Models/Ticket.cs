using System;
using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Api.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Open"; // Open, In Progress, Resolved, Closed
        
        public string Priority { get; set; } = "Medium"; // Low, Medium, High
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ResolvedAt { get; set; }
        
        public string? CreatedBy { get; set; }
        
        public string? AssignedTo { get; set; }
    }
}

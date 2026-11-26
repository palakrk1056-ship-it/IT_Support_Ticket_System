using System;
using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Web.Models
{
    public class TicketViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Open";
        
        public string Priority { get; set; } = "Medium";
        
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }
        
        [Display(Name = "Resolved At")]
        public DateTime? ResolvedAt { get; set; }
        
        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }
        
        [Display(Name = "Assigned To")]
        public string? AssignedTo { get; set; }
    }
}

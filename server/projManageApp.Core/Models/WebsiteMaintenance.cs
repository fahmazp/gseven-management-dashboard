using System.ComponentModel.DataAnnotations;

namespace projManageApp.Core.Models
{
    public class WebsiteMaintenance
    {
        [Key]                         // <-- Add this
        public int MaintenanceId { get; set; }

        public int ClientId { get; set; }
        public int? ProjectId { get; set; }

        public string? DomainName { get; set; }
        public DateTime? DomainExpiry { get; set; }
        public string? HostingProvider { get; set; }
        public DateTime? HostingExpiry { get; set; }
        public DateTime? SSLExpiry { get; set; }
        public DateTime? LastRenewalDate { get; set; }
        public DateTime? NextRenewalDue { get; set; }
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public Client Client { get; set; }
        public Project? Project { get; set; }
    }
}

namespace projManageApp.Core.Models
{
    public class Client
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Project> Projects { get; set; } = [];
        public List<WebsiteMaintenance> WebsiteMaintenances { get; set; } = new();

    }
}

namespace projManageApp.Core.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public int ClientId { get; set; }

        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation (OPTIONAL + INITIALIZED)
        public Client? Client { get; set; }
        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}

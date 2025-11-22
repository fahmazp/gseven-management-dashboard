namespace projManageApp.Core.Models
{
    public class ProjectTask
    {
        public int ProjectTaskId { get; set; }
        public int ProjectId { get; set; }

        public string TaskName { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }  // Pending, InProgress, Done
        public DateTime? DueDate { get; set; }

        // Navigation
        public Project Project { get; set; }
    }
}

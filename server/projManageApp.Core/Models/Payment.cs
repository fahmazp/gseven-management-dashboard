namespace projManageApp.Core.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int ProjectId { get; set; }

        public decimal Amount { get; set; }
        public string PaymentType { get; set; } // Domain, Hosting, Development
        public DateTime PaymentDate { get; set; }
        public string? Notes { get; set; }

        // Navigation
        public Project Project { get; set; }
    }
}

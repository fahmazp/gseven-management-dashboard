namespace projManageApp.Core.DTOs.Clients
{
    public class UpdateClientDto
    {
        public string ClientName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }
}

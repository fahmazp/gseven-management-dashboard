using System;

namespace projManageApp.Core.DTOs.Clients
{
    public class ClientResponseDto
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

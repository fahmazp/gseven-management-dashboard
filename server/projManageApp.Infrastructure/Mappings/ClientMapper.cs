using projManageApp.Core.DTOs.Clients;
using projManageApp.Core.Models;

namespace projManageApp.Infrastructure.Mappings
{
    public static class ClientMapper
    {
        public static ClientResponseDto ToResponseDto(this Client c)
            => new ClientResponseDto
            {
                ClientId = c.ClientId,
                ClientName = c.ClientName,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                CreatedAt = c.CreatedAt
            };

        public static Client ToEntity(this CreateClientDto dto)
            => new Client
            {
                ClientName = dto.ClientName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                CreatedAt = DateTime.UtcNow
            };

        public static void MapToEntity(this UpdateClientDto dto, Client target)
        {
            target.ClientName = dto.ClientName;
            target.Email = dto.Email;
            target.Phone = dto.Phone;
            target.Address = dto.Address;
            // keep CreatedAt untouched
        }
    }
}

using projManageApp.Core.Models;

namespace projManageApp.Infrastructure.Repositories.Clients
{
    public interface IClientRepository
    {
        Task<List<Client>> GetAllAsync();
        Task<Client?> GetByIdAsync(int id);
        Task<Client> AddAsync(Client client);
        Task UpdateAsync(Client client);
        Task DeleteAsync(Client client);
        Task<bool> ExistsAsync(int id);
    }
}

using projManageApp.Core.Models;

namespace projManageApp.Core.Interfaces
{
    public interface IClientService
    {
        Task<IEnumerable<Client>> GetAllClientsAsync();
        Task<Client?> GetClientByIdAsync(int clientId);
        Task<Client> CreateClientAsync(Client client);
        Task<bool> UpdateClientAsync(int clientId, Client updatedClient);
        Task<bool> DeleteClientAsync(int clientId);
    }
}

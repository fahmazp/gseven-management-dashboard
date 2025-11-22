using projManageApp.Core.Interfaces;
using projManageApp.Core.Models;
using projManageApp.Infrastructure.Repositories.Clients;

namespace projManageApp.Infrastructure.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepo;

        public ClientService(IClientRepository clientRepo)
        {
            _clientRepo = clientRepo;
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync()
        {
            return await _clientRepo.GetAllAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int clientId)
        {
            return await _clientRepo.GetByIdAsync(clientId);
        }

        public async Task<Client> CreateClientAsync(Client client)
        {
            client.CreatedAt = DateTime.UtcNow;
            return await _clientRepo.AddAsync(client);
        }

        public async Task<bool> UpdateClientAsync(int clientId, Client updatedClient)
        {
            var existing = await _clientRepo.GetByIdAsync(clientId);
            if (existing == null)
                return false;

            existing.ClientName = updatedClient.ClientName;
            existing.Email = updatedClient.Email;
            existing.Phone = updatedClient.Phone;
            existing.Address = updatedClient.Address;

            await _clientRepo.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteClientAsync(int clientId)
        {
            var client = await _clientRepo.GetByIdAsync(clientId);
            if (client == null)
                return false;

            await _clientRepo.DeleteAsync(client);
            return true;
        }
    }
}

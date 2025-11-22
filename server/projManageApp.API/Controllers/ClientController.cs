using Microsoft.AspNetCore.Mvc;
using projManageApp.Core.Interfaces;
using projManageApp.Core.Models;

namespace projManageApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        // GET: api/client
        [HttpGet]
        public async Task<IActionResult> GetAllClients()
        {
            var clients = await _clientService.GetAllClientsAsync();
            return Ok(clients);
        }

        // GET: api/client/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(int id)
        {
            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null)
                return NotFound(new { message = "Client not found" });

            return Ok(client);
        }

        // POST: api/client
        [HttpPost]
        public async Task<IActionResult> CreateClient([FromBody] Client client)
        {
            var newClient = await _clientService.CreateClientAsync(client);
            return CreatedAtAction(nameof(GetClientById), new { id = newClient.ClientId }, newClient);
        }

        // PUT: api/client/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, [FromBody] Client client)
        {
            var success = await _clientService.UpdateClientAsync(id, client);
            if (!success)
                return NotFound(new { message = "Client not found" });

            return Ok(new { message = "Client updated" });
        }

        // DELETE: api/client/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var success = await _clientService.DeleteClientAsync(id);
            if (!success)
                return NotFound(new { message = "Client not found" });

            return Ok(new { message = "Client deleted" });
        }
    }
}

//using DentalClinic.core;
//using DentalClinic.Core.Models;
using DentalClinic.Core.Repositories;
using DentlClinic.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DentalClinic.Data.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly DataContext _context;

        public ClientRepository(DataContext context)
        {
            _context = context;
        }

        public async Task< List<Client>> GetClientsAsync()
        {
            return await _context.Clients.Include(c => c.Appointments).ToListAsync();
        }

        public async Task<Client> GetClientByIdAsync(int id)
        {
            return await _context.Clients.FirstOrDefaultAsync(a => a.Id == id);
        }

        public Client Add(Client client)
        {
            _context.Clients.Add(client);
            return client;
        }

        public async Task<Client> UpdateAsync(int id, Client client)
        {
            var a = await GetClientByIdAsync(client.Id);
            a.Name = client.Name;
            a.Address = client.Address;
            a.Phone = client.Phone;
            return a;
        }

        public async Task DeleteAsync(int id)
        {
            var a = await GetClientByIdAsync(id);
            _context.Clients.Remove(a);
        }
        public async Task SaveAsync()
        {
           await _context.SaveChangesAsync();
        }
    }
}

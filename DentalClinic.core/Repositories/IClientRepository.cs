using DentlClinic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalClinic.Core.Repositories
{
    public interface IClientRepository
    {
        public Task<List<Client>> GetClientsAsync();
        public Task<Client> GetClientByIdAsync(int id);
        public Client Add(Client client);
        public Task<Client> UpdateAsync(int id,Client client);
        public Task DeleteAsync(string Identity);
    }
}

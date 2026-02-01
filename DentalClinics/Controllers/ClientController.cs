using DentalClinic.Core.Services;
using DentalClinic.Models;
using DentalClinic.Service;
using DentlClinic.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DentalClinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;
        // GET: api/<ClientCotroller>
        [HttpGet]
        public async Task<IEnumerable<Client>> GetAsync()
        {
            return await _clientService.GetClientsAsync();
        }

        // GET api/<ClientCotroller>/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetAsync(int id)
        {
            var c = await _clientService.GetClientByIdAsync(id);
            if(c!=null) 
                return Ok(c);
            return NotFound();
        }

        // POST api/<ClientCotroller>
        [HttpPost]
        public async Task<ActionResult> PostAsync([FromBody] ClientPostModel value)
        {
            var cli = await _clientService.GetClientByIdAsync(value.Identity);
            if (cli == null)
            {
                var student = _mapper.Map<Client>(value);
                var s = await _clientService.Add(student);
                return Ok(s);
            }
            ////409 - קונפליקט בבקשה
            return Conflict();
        }

        // PUT api/<ClientCotroller>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> PutAsync(int id, [FromBody] Client value)
        {
            var cli = await _clientService.GetClientByIdAsync(id);
            if (cli == null)
                return BadRequest();
            await _clientService.Update(id, cli);
            return Ok();
        }

        // DELETE api/<ClientCotroller>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(string Identity)
        {
            var app= await _clientService.GetClientByIdAsync(Identity);
            if (app == null)
                return BadRequest();
            _clientService.DeleteAsync(Identity);
            return Ok();

        }
    }
}

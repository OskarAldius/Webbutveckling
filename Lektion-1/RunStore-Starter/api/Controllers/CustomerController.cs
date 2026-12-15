using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController(IGenericRepository<Customer> repo) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> ListAllCustomers()
        {
            var customers = await repo.ListAllAsync();
            return Ok(customers);
        }
    }
}

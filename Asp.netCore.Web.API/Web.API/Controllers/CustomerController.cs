using Microsoft.AspNetCore.Mvc;
using Web.API.Repositories;

namespace Web.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [HttpGet]
        public ActionResult GetCustomers()
        {
            return Ok(CustomerDataStore.Current.Customers);
        }

        [HttpGet("{id}")]
        public ActionResult GetCustomerById(int id)
        {
            var customer = _customerRepository.GetById(id);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }

        [HttpGet("username/{username}")]
        public ActionResult GetCustomerByUsername(string username)
        {
            var customer = _customerRepository.GetByUsername(username);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }
    }
}

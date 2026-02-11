using Web.API.Model;

namespace Web.API.Repositories
{
    public interface ICustomerRepository
    {
        IEnumerable<CustomerDto> GetAll();
        CustomerDto? GetById(int id);
        CustomerDto? GetByUsername(string username);
    }
}

using Web.API.Model;

namespace Web.API.Repositories
{
    public interface ICustomerRepository
    {
        CustomerDto? GetById(int id);
        CustomerDto? GetByUsername(string username);
    }
}

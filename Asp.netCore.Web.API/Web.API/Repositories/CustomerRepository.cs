using Web.API.Model;

namespace Web.API.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        public IEnumerable<CustomerDto> GetAll()
        {
            return CustomerDataStore.Current.Customers;
        }

        public CustomerDto? GetById(int id)
        {
            return CustomerDataStore.Current.Customers.FirstOrDefault(c => c.Id == id);
        }

        public CustomerDto? GetByUsername(string username)
        {
            return CustomerDataStore.Current.Customers.FirstOrDefault(c => 
                c.Name.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }
}

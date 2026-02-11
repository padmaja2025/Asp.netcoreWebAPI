using Web.API.Model;

namespace Web.API
{
    public class CustomerDataStore
    {
        public List<CustomerDto> Customers { get; private set; }

        public static CustomerDataStore Current { get; } = new CustomerDataStore();

        public CustomerDataStore()
        {
            Customers = new List<CustomerDto>()
            {
                new CustomerDto()
                {
                    Id = 1,
                    Name = "John Doe",
                    Address = "123 Main Street, New York, NY 10001",
                    PhoneNumber = "+1-555-123-4567"
                },
                new CustomerDto()
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Address = "456 Oak Avenue, Los Angeles, CA 90001",
                    PhoneNumber = "+1-555-987-6543"
                },
                new CustomerDto()
                {
                    Id = 3,
                    Name = "Bob Johnson",
                    Address = "789 Pine Road, Chicago, IL 60601",
                    PhoneNumber = "+1-555-456-7890"
                }
            };
        }
    }
}

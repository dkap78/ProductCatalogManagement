using Catalog.Core.DTOs.Customer;

namespace Catalog.Data.Repositories.Interface
{
    public interface ICustomerRepository
    {
        Task<int> CreateCustomerAsync(CreateCustomerRequest request);

        Task<CustomerResponse?> GetCustomerByEmailAsync(string email);
    }
}

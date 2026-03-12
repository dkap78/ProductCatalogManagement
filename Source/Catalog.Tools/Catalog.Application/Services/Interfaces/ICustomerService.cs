using Catalog.Core.DTOs.Customer;

namespace Catalog.Application.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<int> CreateCustomerAsync(CreateCustomerRequest request);

        Task<CustomerResponse?> GetCustomerByEmailAsync(string email);
    }
}

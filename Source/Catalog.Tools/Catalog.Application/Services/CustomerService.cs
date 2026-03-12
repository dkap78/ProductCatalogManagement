using Catalog.Application.Services.Interfaces;
using Catalog.Core.DTOs.Customer;
using Catalog.Data.Repositories.Interface;
using Catalog.Infrastructure.DataAccess;

namespace Catalog.Application.Services
{
    public class CustomerService : ICustomerService
    {
        #region Variables
        private readonly ICustomerRepository _repository;
        private readonly ISystemLogRepository _logRepository;
        private readonly TransactionScopeManager _transaction;
        #endregion

        #region Constructor
        public CustomerService(ICustomerRepository repository, ISystemLogRepository logRepository, TransactionScopeManager transaction)
        {
            _repository = repository;
            _logRepository = logRepository;
            _transaction = transaction;
        }
        #endregion

        #region Public Methods
        public async Task<int> CreateCustomerAsync(CreateCustomerRequest request)
        {
            return await _repository.CreateCustomerAsync(request);
        }

        public async Task<CustomerResponse?> GetCustomerByEmailAsync(string email)
        {
            return await _repository.GetCustomerByEmailAsync(email);
        }
        #endregion
    }
}
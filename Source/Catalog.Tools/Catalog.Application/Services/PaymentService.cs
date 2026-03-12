using Catalog.Application.Services.Interfaces;
using Catalog.Core.DTOs.Payment;
using Catalog.Data.Repositories.Interface;
using Catalog.Infrastructure.DataAccess;

namespace Catalog.Application.Services
{
    public class PaymentService : IPaymentService
    {
        #region Variables
        private readonly IPaymentRepository _repository;
        private readonly ISystemLogRepository _logRepository;
        private readonly TransactionScopeManager _transaction;
        #endregion

        #region Constructor
        public PaymentService(IPaymentRepository repository, ISystemLogRepository logRepository, TransactionScopeManager transaction)
        {
            _repository = repository;
            _logRepository = logRepository;
            _transaction = transaction;
        }
        #endregion

        #region Public Methods
        public async Task AddPaymentAsync(AddPaymentRequest request)
        {
            await _repository.AddPaymentAsync(request);
        }

        public async Task<List<PaymentHistoryResponse>> GetPaymentsAsync(int catalogId)
        {
            return await _repository.GetPaymentsAsync(catalogId);
        }
        #endregion
    }
}
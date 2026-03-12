using Catalog.Core.DTOs.Payment;

namespace Catalog.Data.Repositories.Interface
{
    public interface IPaymentRepository
    {
        Task AddPaymentAsync(AddPaymentRequest request);

        Task<List<PaymentHistoryResponse>> GetPaymentsAsync(int catalogId);
    }
}

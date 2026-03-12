using Catalog.Core.DTOs.Payment;

namespace Catalog.Application.Services.Interfaces
{
    public interface IPaymentService
    {
        Task AddPaymentAsync(AddPaymentRequest request);

        Task<List<PaymentHistoryResponse>> GetPaymentsAsync(int catalogId);
    }
}

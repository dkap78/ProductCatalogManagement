using Catalog.Application.Services.Interfaces;
using Catalog.Core.Common;
using Catalog.Core.DTOs.Payment;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        #region Constructor
        public PaymentController(IPaymentService service)
        {
            _service = service;
        }
        #endregion

        #region API
        [HttpPost]
        public async Task<ApiResponse<string>> AddPayment(AddPaymentRequest request)
        {
            await _service.AddPaymentAsync(request);

            return ApiResponse<string>.Ok("Payment recorded");
        }

        [HttpGet("{catalogId}")]
        public async Task<ApiResponse<List<PaymentHistoryResponse>>> GetPayments(int catalogId)
        {
            var result = await _service.GetPaymentsAsync(catalogId);

            return ApiResponse<List<PaymentHistoryResponse>>.Ok(result);
        }
        #endregion
    }
}

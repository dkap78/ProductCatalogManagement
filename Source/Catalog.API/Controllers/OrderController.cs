using Catalog.Application.Services.Interfaces;
using Catalog.Core.Common;
using Catalog.Core.DTOs.Order;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/order")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;

        #region Constructor
        public OrderController(IOrderService service)
        {
            _service = service;
        }
        #endregion

        #region API
        [HttpPost]
        public async Task<ApiResponse<string>> CreateOrder(CreateOrderRequest request)
        {
            await _service.CreateOrderAsync(request);

            return ApiResponse<string>.Ok("Order created");
        }

        [HttpGet("{orderId}")]
        public async Task<ApiResponse<OrderResponse?>> GetOrder(int orderId)
        {
            var result = await _service.GetOrderByIdAsync(orderId);

            return ApiResponse<OrderResponse?>.Ok(result);
        }
        #endregion
    }
}

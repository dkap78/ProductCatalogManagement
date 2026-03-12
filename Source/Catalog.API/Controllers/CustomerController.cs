using Catalog.Application.Services.Interfaces;
using Catalog.Core.Common;
using Catalog.Core.DTOs.Customer;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        #region Constructor
        public CustomerController(ICustomerService service)
        {
            _service = service;
        }
        #endregion

        #region API
        [HttpPost]
        public async Task<ApiResponse<int>> CreateCustomer(
            [FromBody] CreateCustomerRequest request)
        {
            var id = await _service.CreateCustomerAsync(request);

            return ApiResponse<int>.Ok(id);
        }

        [HttpGet("{email}")]
        public async Task<ApiResponse<CustomerResponse?>> GetCustomer(string email)
        {
            var result = await _service.GetCustomerByEmailAsync(email);

            return ApiResponse<CustomerResponse?>.Ok(result);
        }
        #endregion
    }
}

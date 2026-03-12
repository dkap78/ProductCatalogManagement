namespace Catalog.Core.DTOs.Customer
{
    public class CreateCustomerRequest
    {
        #region Properties
        public string CustomerType { get; set; }

        public string CustomerName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string CompanyName { get; set; }
        #endregion
    }
}

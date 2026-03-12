namespace Catalog.Core.DTOs.Customer
{
    public class CustomerResponse
    {
        #region Properties
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }
        #endregion
    }
}

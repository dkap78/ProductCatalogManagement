namespace Catalog.Core.Entities
{
    public class Customer
    {
        #region Properties
        public int CustomerId { get; set; }

        public string CustomerType { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public string? CompanyName { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedOn { get; set; }
        #endregion
    }
}

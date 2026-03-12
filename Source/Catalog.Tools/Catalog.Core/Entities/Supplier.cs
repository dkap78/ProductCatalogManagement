namespace Catalog.Core.Entities
{
    public class Supplier
    {
        #region Properties
        public int SupplierId { get; set; }

        public string SupplierCode { get; set; } = string.Empty;

        public string SupplierName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public bool IsActive { get; set; }
        #endregion
    }
}
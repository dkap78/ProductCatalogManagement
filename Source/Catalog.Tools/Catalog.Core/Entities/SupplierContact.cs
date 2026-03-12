namespace Catalog.Core.Entities
{
    public class SupplierContact
    {
        #region Properties
        public int SupplierContactId { get; set; }

        public int SupplierId { get; set; }

        public string ContactPerson { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public bool IsPrimary { get; set; }
        #endregion
    }
}
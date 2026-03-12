namespace Catalog.Core.Entities
{
    public class CatalogSelection
    {
        #region Properties
        public int SelectionId { get; set; }

        public int CatalogId { get; set; }

        public int CatalogProductId { get; set; }

        public int Quantity { get; set; }

        public decimal SelectedPrice { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public DateTime SelectedOn { get; set; }
        #endregion
    }
}

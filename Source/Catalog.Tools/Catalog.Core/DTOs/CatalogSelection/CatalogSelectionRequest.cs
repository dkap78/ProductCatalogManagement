namespace Catalog.Core.DTOs.CatalogSelection
{
    public class CatalogSelectionRequest
    {
        #region Properties
        public int CatalogProductId { get; set; }

        public int Quantity { get; set; }

        public decimal SelectedPrice { get; set; }

        public string CurrencyCode { get; set; }
        #endregion
    }
}
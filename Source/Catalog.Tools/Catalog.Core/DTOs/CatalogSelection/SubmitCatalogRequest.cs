namespace Catalog.Core.DTOs.CatalogSelection
{
    public class SubmitCatalogRequest
    {
        #region Properties
        public int CatalogId { get; set; }

        public string CustomerEmail { get; set; }

        public List<CatalogSelectionRequest> Selections { get; set; }
        #endregion
    }
}

namespace Catalog.Core.DTOs.Catalog
{
    public class CatalogResponse
    {
        #region Properties
        public int CatalogId { get; set; }

        public string CatalogCode { get; set; }

        public string AccessToken { get; set; }

        public DateTime ValidTill { get; set; }

        public bool IsSubmitted { get; set; }
        #endregion
    }
}
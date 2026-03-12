namespace Catalog.Core.Entities
{
    public class Catalog
    {
        #region Properties
        public int CatalogId { get; set; }

        public string CatalogCode { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public string AccessToken { get; set; } = string.Empty;

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTill { get; set; }

        public bool IsSubmitted { get; set; }

        public string CatalogStatus { get; set;  } = string.Empty;

        public DateTime CreatedOn { get; set; }
        #endregion
    }
}

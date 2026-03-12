namespace Catalog.Core.DTOs.Catalog
{
    public class CatalogSessionOpenRequest
    {
        public int CatalogId { get; set; }

        public string SessionToken { get; set; }
    }
}

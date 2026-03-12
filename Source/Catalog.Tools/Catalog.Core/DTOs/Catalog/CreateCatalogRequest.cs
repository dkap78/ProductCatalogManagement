namespace Catalog.Core.DTOs.Catalog
{
    public class CreateCatalogRequest
    {
        public string CatalogCode { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public DateTime ValidTill { get; set; }

        public List<CreateCatalogProductDto> Products { get; set; } = new();
    }
}

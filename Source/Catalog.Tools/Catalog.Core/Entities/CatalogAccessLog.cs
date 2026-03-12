namespace Catalog.Core.Entities
{
    public class CatalogAccessLog
    {
        #region Properties
        public int AccessLogId { get; set; }

        public int CatalogId { get; set; }

        public DateTime AccessTime { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? IPAddress { get; set; }
        #endregion
    }
}
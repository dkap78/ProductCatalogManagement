namespace Catalog.Core.Entities
{
    public class Currency
    {
        #region Properties
        public string CurrencyCode { get; set; } = string.Empty;

        public string CurrencyName { get; set; } = string.Empty;

        public string Symbol { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        #endregion
    }
}

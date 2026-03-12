namespace Catalog.Core.Entities
{
    public class PaymentMode
    {
        #region Properties
        public int PaymentModeId { get; set; }

        public string ModeName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        #endregion
    }
}

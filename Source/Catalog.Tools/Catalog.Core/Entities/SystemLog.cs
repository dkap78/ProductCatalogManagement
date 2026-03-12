namespace Catalog.Core.Entities
{
    public class SystemLog
    {
        #region Properties
        public long LogId { get; set; }

        public string LogLevel { get; set; } = string.Empty;

        public string ModuleName { get; set; } = string.Empty;

        public string EntityName { get; set; } = string.Empty;

        public string EntityId { get; set; } = string.Empty;

        public string ActionName { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string? AdditionalData { get; set; }

        public int? UserId { get; set; }

        public string? UserEmail { get; set; }

        public string? IPAddress { get; set; }

        public DateTime CreatedOn { get; set; }
        #endregion
    }
}
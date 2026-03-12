namespace Catalog.Data.Repositories.Interface
{
    public interface ISystemLogRepository
    {
        Task WriteLogAsync(
                string logLevel,
                string moduleName,
                string entityName,
                string entityId,
                string actionName,
                string message,
                string? additionalData,
                int? userId,
                string? userEmail,
                string? ipAddress);
    }
}

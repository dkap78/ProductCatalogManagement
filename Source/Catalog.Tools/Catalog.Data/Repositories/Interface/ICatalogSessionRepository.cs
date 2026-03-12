namespace Catalog.Data.Repositories.Interface
{
    public interface ICatalogSessionRepository
    {
        Task OpenSessionAsync(int catalogId, string sessionToken, string ip, string userAgent);

        Task HeartbeatAsync(string sessionToken);

        Task CloseSessionAsync(string sessionToken);
    }
}

using Catalog.Core.Entities;

namespace Catalog.Data.Repositories.Interface
{
    public interface ISupplierRepository
    {
        Task<List<Supplier>> GetSuppliersAsync();
    }
}

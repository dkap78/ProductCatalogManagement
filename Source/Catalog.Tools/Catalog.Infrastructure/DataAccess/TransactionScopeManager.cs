using System.Transactions;

namespace Catalog.Infrastructure.DataAccess
{
    public class TransactionScopeManager
    {
        #region Static Methods
        public async Task ExecuteAsync(Func<Task> action)
        {
            using var scope = new TransactionScope(
            TransactionScopeAsyncFlowOption.Enabled);

            await action();

            scope.Complete();
        }

        public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
        {
            using var scope = new TransactionScope(
            TransactionScopeAsyncFlowOption.Enabled);

            var result = await action();

            scope.Complete();

            return result;
        }
        #endregion
    }
}

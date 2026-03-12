using Serilog;

namespace Catalog.Infrastructure.Logging
{
    public class PerformanceLogger
    {
        public async Task<T> TrackAsync<T>(string operation, Func<Task<T>> action)
        {
            var start = DateTime.UtcNow;

            var result = await action();

            var elapsed = DateTime.UtcNow - start;

            Log.Information(
                "Operation {Operation} executed in {Elapsed} ms",
                operation,
                elapsed.TotalMilliseconds);

            return result;
        }

        public async Task TrackAsync(string operation, Func<Task> action)
        {
            var start = DateTime.UtcNow;

            await action();

            var elapsed = DateTime.UtcNow - start;

            Log.Information(
                "Operation {Operation} executed in {Elapsed} ms",
                operation,
                elapsed.TotalMilliseconds);
        }
    }
}

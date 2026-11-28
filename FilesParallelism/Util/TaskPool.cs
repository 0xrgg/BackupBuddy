namespace BackupBuddy.Util
{
    public sealed class TaskPool<TInput, UInput, TResult>
    {
        private readonly int _poolCount;

        public TaskPool(int poolCount)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(poolCount);

            _poolCount = poolCount;
        }

        public async Task<IReadOnlyList<TResult>> RunAsync(
            IEnumerable<TInput> inputs,
            UInput input,
            Func<TInput, UInput, Task<TResult>> method,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(inputs);
            ArgumentNullException.ThrowIfNull(method);

            using var semaphore = new SemaphoreSlim(_poolCount);

            var tasks = inputs.Select(async i =>
            {
                await semaphore.WaitAsync(cancellationToken);

                try
                {
                    return await Task.Run(() => method(i, input), cancellationToken);
                }
                finally
                {
                    semaphore.Release();
                }
            });

            return await Task.WhenAll(tasks);
        }
    }
}
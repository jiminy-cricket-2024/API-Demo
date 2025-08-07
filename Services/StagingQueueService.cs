using System.Collections.Concurrent;

namespace BatchHangfireAPI.Services
{
    public class StagingQueueService<T>
    {
        private readonly ConcurrentQueue<T> _queue = new();
        private readonly object _lock = new();

        public void Enqueue(T item)
        {
            _queue.Enqueue(item);
        }

        public int Count => _queue.Count;

        public bool ShouldFlush(int maxBatchSize) => _queue.Count >= maxBatchSize;

        public List<T> Flush()
        {
            lock (_lock)
            {
                var list = new List<T>();
                while (_queue.TryDequeue(out var item))
                    list.Add(item);

                return list;
            }
        }
    }
}
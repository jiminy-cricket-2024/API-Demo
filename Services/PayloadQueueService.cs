using System.Collections.Concurrent;
using BatchHangfireAPI.Models;

namespace BatchHangfireAPI.Services
{
    public class PayloadQueueService
    {
        private readonly ConcurrentQueue<OrdersRoot> _queue = new();
        private const int MaxBatchSize = 100;

        public void Enqueue(OrdersRoot payload)
        {
            _queue.Enqueue(payload);
        }

        public List<OrdersRoot> DequeueBatch()
        {
            var batch = new List<OrdersRoot>();
            while (batch.Count < MaxBatchSize && _queue.TryDequeue(out var item))
            {
                batch.Add(item);
            }
            return batch;
        }

        public int Count => _queue.Count;

        public bool ShouldProcessNow() => Count >= MaxBatchSize;
    }
}
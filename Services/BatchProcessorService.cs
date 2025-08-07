using System;
using System.Threading.Tasks;
using BatchHangfireAPI.Models;

namespace BatchHangfireAPI.Services
{
    public class BatchProcessorService
    {
        private readonly StagingQueueService<OrdersRoot> _queueService;

        public BatchProcessorService(StagingQueueService<OrdersRoot> queueService)
        {
            _queueService = queueService;
        }

        public async Task FlushAndInsertAsync()
        {
            var batch = _queueService.Flush();
            if (batch.Count == 0) return;

            Console.WriteLine($">>> Inserting batch of {batch.Count} items...");
            foreach (var item in batch)
            {
                Console.WriteLine($"[Inserted] ID: {item.Id}, Data: {item.Data}");
            }

            await Task.CompletedTask;
        }

        public async Task TryInsertIfThresholdAsync()
        {
            if (_queueService.ShouldFlush(100))
            {
                await FlushAndInsertAsync();
            }
        }
    }
}
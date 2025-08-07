using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
using BatchHangfireAPI.Models;
using BatchHangfireAPI.Services;

namespace BatchHangfireAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PayloadController : ControllerBase
    {
        private readonly StagingQueueService<OrdersRoot> _queueService;
        private readonly BatchProcessorService _processor;
        private readonly OrdersPayloadToDatabaseMapperService _databaseMapperService;
        
        public PayloadController(StagingQueueService<OrdersRoot> queueService, BatchProcessorService processor, OrdersPayloadToDatabaseMapperService databaseMapperService)
        {
            _queueService = queueService;
            _processor = processor;
            _databaseMapperService = databaseMapperService;
        }

        [HttpPost]
        public IActionResult Post(OrdersRoot rawPayload)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<OrdersRoot>(rawPayload.GetRawText());
                    if (dto != null)
                    {
                        var mappedOrder = _databaseMapperService.Map(dto);
                        _queueService.Enqueue(mappedOrder);
                        await _processor.TryInsertIfThresholdAsync();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Deserialization failed: {ex.Message}");
                }
            });

            return Accepted(new { message = "Payload accepted for processing." });
        }
    }
}
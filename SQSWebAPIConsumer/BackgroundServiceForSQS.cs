
using SQSWebAPIConsumer.Models;

namespace SQSWebAPIConsumer
{
    public sealed class BackgroundServiceForSQS(ReceiveMessage receiveMessage) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await receiveMessage.ReceiveMessageAsync<List<Order>>(stoppingToken);
        }
    }
}

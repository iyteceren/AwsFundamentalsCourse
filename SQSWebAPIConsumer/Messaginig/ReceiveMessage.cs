using Amazon.SQS.Model;
using Amazon.SQS;
using System.Text.Json;

public sealed class ReceiveMessage
{
    public async Task ReceiveMessageAsync<T>(CancellationToken cancellationToken = default)
    {
        var sqsClient = new AmazonSQSClient();

        var queueUrlResponse = await sqsClient.GetQueueUrlAsync("customers", cancellationToken);
        var receiveMessageRequest = new ReceiveMessageRequest
        {
            QueueUrl = queueUrlResponse.QueueUrl,
            AttributeNames = new List<string> { "All" },
            MessageAttributeNames = new List<string> { "All" },
        };

        while (!cancellationToken.IsCancellationRequested) // 🔹 burada da düzeltme yaptım
        {
            var response = await sqsClient.ReceiveMessageAsync(receiveMessageRequest, cancellationToken);

            foreach (var msg in response.Messages)
            {
                await Console.Out.WriteLineAsync($"Message Id: {msg.MessageId}");

                T? data = JsonSerializer.Deserialize<T>(msg.Body);

                await sqsClient.DeleteMessageAsync(queueUrlResponse.QueueUrl, msg.ReceiptHandle);
            }

            await Task.Delay(100, cancellationToken);
        }
    }
}

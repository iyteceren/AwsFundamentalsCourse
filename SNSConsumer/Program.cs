using Amazon;
using Amazon.SQS;
using Amazon.SQS.Model;

var queueName = args.Length == 1 ? args[0] : "customers";
var region = RegionEndpoint.USEast1; // senin bölgen
var sqsClient = new AmazonSQSClient(region);

var queueUrlResponse = await sqsClient.GetQueueUrlAsync(queueName);

var receiveMessageRequest = new ReceiveMessageRequest
{
    QueueUrl = queueUrlResponse.QueueUrl,
    AttributeNames = new List<string>() { "All" },
    MessageAttributeNames = new List<string>() { "All" },
    WaitTimeSeconds = 5 // kısa polling bekleme süresi
};

var cts = new CancellationTokenSource();

while (!cts.IsCancellationRequested)
{
    var response = await sqsClient.ReceiveMessageAsync(receiveMessageRequest, cts.Token);

    if (response?.Messages == null || response.Messages.Count == 0)
    {
        Console.WriteLine("Kuyrukta mesaj yok, bekleniyor...");
        await Task.Delay(1000, cts.Token);
        continue;
    }

    foreach (var message in response.Messages)
    {
        Console.WriteLine($"Message Id: {message.MessageId}");
        Console.WriteLine($"Message Body: {message.Body}");

        await sqsClient.DeleteMessageAsync(queueUrlResponse.QueueUrl, message.ReceiptHandle, cts.Token);
        Console.WriteLine("Mesaj silindi.\n");
    }

    await Task.Delay(1000, cts.Token);
}


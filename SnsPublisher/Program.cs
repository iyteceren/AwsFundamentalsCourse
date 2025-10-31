using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using System.Text.Json;



var snsClient = new AmazonSimpleNotificationServiceClient(Amazon.RegionEndpoint.USEast1);

// 1️⃣ Topic kontrol et / oluştur
var topicArnResponse = await snsClient.FindTopicAsync("customers");
if (topicArnResponse == null)
{
    var createTopicResponse = await snsClient.CreateTopicAsync("customers");
    topicArnResponse = new Topic { TopicArn = createTopicResponse.TopicArn };
}

// 2️⃣ Gönderilecek mesaj
var message = new
{
    Name = "Cerengül Kayhan",
    Age = 27
};

// 3️⃣ Publish isteği
var publishRequest = new PublishRequest
{
    TopicArn = topicArnResponse.TopicArn,
    Message = JsonSerializer.Serialize(message),
    MessageAttributes = new Dictionary<string, MessageAttributeValue>
    {
        {
            "MessageType", new MessageAttributeValue
            {
                DataType = "String",
                StringValue = "User"
            }
        }
    }
};

// 4️⃣ Mesajı gönder
var response = await snsClient.PublishAsync(publishRequest);
Console.WriteLine($"Message sent to topic: {topicArnResponse.TopicArn}");

using Amazon.SQS;
using Amazon.SQS.Model;
using System.Text.Json;

string accessKey = "";
    string secreKey="";
var region = Amazon.RegionEndpoint.USEast1;

var sqsClient = new AmazonSQSClient(region);

var customer = new
{
    FirstName = "Ceren",
    LastName = "Kayhan",
    Age = "27"
};
var queueUrlResponse = await sqsClient.GetQueueUrlAsync("customers");
var sendMessageRequest = new SendMessageRequest
{
    QueueUrl = queueUrlResponse.QueueUrl,
    MessageBody = JsonSerializer.Serialize(customer)
};
var response=await sqsClient.SendMessageAsync(sendMessageRequest); ;
Console.ReadLine();
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime.Internal;
using CustomersWebAPI.DTOs;
using CustomersWebAPI.Models;
using System.Net;
using System.Reflection.Metadata;
using System.Text.Json;
using Amazon.DynamoDBv2.DocumentModel;
using Document = Amazon.DynamoDBv2.DocumentModel.Document;
using Swashbuckle.AspNetCore.SwaggerGen;
using Amazon.Runtime.Internal.Transform;


namespace CustomersWebAPI.Repositories
{
    public sealed class CustomerRepository(IAmazonDynamoDB dynamoDb)
    {
        private readonly string tableName = "customers";
        public async Task<bool> CreateAsync(CreateCustomerDto request)
        {
            Customer customer = new()
            {
                //Id=request.Id,
                Address = request.Address,
                Name = request.Name
            };
            var customerAsJson = JsonSerializer.Serialize(customer);
            var customerAsAttributes = Document.FromJson(customerAsJson).ToAttributeMap();
            var updateItemRequest = new PutItemRequest
            {
                TableName = tableName,
                Item = customerAsAttributes,
                ConditionExpression = "attribute_not_exists(pk) and attribute_not_exists(sk)"
            };
            var response = await dynamoDb.PutItemAsync(updateItemRequest);
            return response.HttpStatusCode == HttpStatusCode.OK;
        }
        public async Task<bool> UpdateAsync(UpdateCustomerDto request,DateTime requestStarted)
        {
            Customer customer = new()
            {
                Id = request.Id,
                Address = request.Address,
                Name = request.Name,
              
                UpdatedAt = DateTime.UtcNow,
            };
            var customerAsJson = JsonSerializer.Serialize(customer);
            var customerAsAttributes = Document.FromJson(customerAsJson).ToAttributeMap();
            var updateItemRequest = new PutItemRequest
            {
                TableName = tableName,
                Item = customerAsAttributes,
                ConditionExpression = "UpdatedAt <:requestStarted",
                ExpressionAttributeValues =new Dictionary<string,AttributeValue>
                {
                    ":requestStarted",new AttributeValue{S=requestStarted.ToString("0")}
                }

            };
            var response = await dynamoDb.PutItemAsync(updateItemRequest);
            return response.HttpStatusCode == HttpStatusCode.OK;
        }

        public async Task<bool> DeleteByIdAsync(Guid id)
        {
            var deletedItemRequest = new DeleteItemRequest
            {
                TableName = tableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    { "pk", new AttributeValue { S = id.ToString() } },

                    { "sk", new AttributeValue { S = id.ToString() } },
                }
            };
                var response=await dynamoDb.DeleteItemAsync(deletedItemRequest);
                return response.HttpStatusCode == HttpStatusCode.OK;
            }
        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            var scanRequest = new ScanRequest
            {
                TableName = tableName,
            };
            var response = await dynamoDb.ScanAsync(scanRequest);
            return response.Items.Select(s =>
            {
                var json = Document.FromAttributeMap(s).ToJson();
                return JsonSerializer.Deserialize<CustomerDto>(json);
            })!;
        }
    }

}

using Amazon.SQS.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SQSWebAPIPublisher.Messaging;
using SQSWebAPIPublisher.Models;

namespace SQSWebAPIPublisher.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BasketsController(SendMessage sqs) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> CreateOrder()
        {
            List<Basket> baskets = Basket.GetAll();
            List<Order> orders = new List<Order>();
            foreach (var basket in baskets)
            {
                Order order = new()
                {
                    Price = basket.Price,
                    ProductName = basket.ProductName,
                    Quantity = basket.Quantity,
                };
                orders.Add(order);
            }
            //Db işlemleri
            //Mail gönderme

            await sqs.SendMessageAsync(orders, CancellationToken.None);
            return Ok(new { Message = "Sipariş başarıyla oluşturuldu" });

        }
    }
       
}

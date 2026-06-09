using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace GamestopFunctions
{
    public class AddToCartFunction
    {
        [Function("AddToCart")]
        [QueueOutput("orders-queue", Connection = "AzureWebJobsStorage")]
        public async Task<string> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post",
             Route = "cart/add")] HttpRequestData req,
            FunctionContext context)
        {
            var logger = context.GetLogger("AddToCart");

            string body = await new StreamReader(req.Body).ReadToEndAsync();
            var order = JsonSerializer.Deserialize<OrderRequest>(body)
                ?? throw new ArgumentException("Invalid order payload");

            string message = JsonSerializer.Serialize(new
            {
                OrderId = Guid.NewGuid(),
                order.GameId,
                order.UserId,
                order.Quantity,
                Timestamp = DateTime.UtcNow
            });

            logger.LogInformation($"Order queued: {message}");
            return message;
        }
    }

    public record OrderRequest(string GameId, string UserId, int Quantity);
}
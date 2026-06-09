using Microsoft.Azure.Functions.Worker;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GamestopFunctions
{
    public class ProcessOrderFunction
    {
        [Function("ProcessOrder")]
        public async Task Run(
            [QueueTrigger("orders-queue", Connection = "AzureWebJobsStorage")]
            string message,
            FunctionContext context)
        {
            var logger = context.GetLogger("ProcessOrder");
            logger.LogInformation($"Processing order: {message}");

            var order = JsonSerializer.Deserialize<JsonElement>(message);
            string gameId = order.GetProperty("GameId").GetString() ?? "";
            int quantity = order.GetProperty("Quantity").GetInt32();

            string connStr = Environment.GetEnvironmentVariable("SqlConnectionString") ?? "";
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "UPDATE Games SET StockCount = StockCount - @qty WHERE GameId = @id",
                conn);
            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@id", gameId);
            await cmd.ExecuteNonQueryAsync();

            logger.LogInformation($"Stock updated for game {gameId}");
        }
    }
}
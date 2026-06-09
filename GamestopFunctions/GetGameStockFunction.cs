using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Net;

namespace GamestopFunctions
{
    public class GetGameStockFunction
    {
        [Function("GetGameStock")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get",
             Route = "games/{gameId}/stock")] HttpRequestData req,
            string gameId,
            FunctionContext context)
        {
            var logger = context.GetLogger("GetGameStock");
            logger.LogInformation($"Fetching stock for game: {gameId}");

            string connStr = Environment.GetEnvironmentVariable("SqlConnectionString") ?? "";
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "SELECT GameId, Title, StockCount, Price FROM Games WHERE GameId = @id",
                conn);
            cmd.Parameters.AddWithValue("@id", gameId);
            var reader = await cmd.ExecuteReaderAsync();

            object result = reader.Read()
                ? new
                {
                    GameId = reader["GameId"],
                    Title = reader["Title"],
                    Stock = reader["StockCount"],
                    Price = reader["Price"]
                }
                : new { Error = "Game not found" };

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);
            return response;
        }
    }
}
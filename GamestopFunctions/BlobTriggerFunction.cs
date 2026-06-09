using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace GamestopFunctions
{
    public class BlobTriggerFunction
    {
        [Function("BlobTriggerImageProcessor")]
        public async Task Run(
            [BlobTrigger("game-covers/{name}",
             Connection = "AzureWebJobsStorage")] Stream imageStream,
            string name,
            FunctionContext context)
        {
            var logger = context.GetLogger("BlobTrigger");
            logger.LogInformation($"Image uploaded: {name}, Size: {imageStream.Length} bytes");

            var tableClient = new TableClient(
                Environment.GetEnvironmentVariable("AzureWebJobsStorage"),
                "AuditLogs");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity("ImageUploads", Guid.NewGuid().ToString())
            {
                { "FileName", name },
                { "SizeBytes", imageStream.Length },
                { "ProcessedAt", DateTime.UtcNow.ToString("O") }
            };

            await tableClient.AddEntityAsync(entity);
            logger.LogInformation($"Audit log written for {name}");
        }
    }
}
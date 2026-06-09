using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;
using Game.Models; // ← your actual project namespace

namespace Game.Controllers
{
    public class GamesController : Controller
    {
        private readonly IConfiguration _config;

        public GamesController(IConfiguration config)
        {
            _config = config;
        }

        // ─── Index / List Games ──────────────────────────────────────
        public IActionResult Index()
        {
            return View();
        }

        // ─── Blob: Upload Cover Image ────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> UploadCoverImage(IFormFile file, int gameId)
        {
            string connStr = _config["AzureStorage:ConnectionString"] ?? "";
            var containerClient = new BlobContainerClient(connStr, "game-covers");
            await containerClient.CreateIfNotExistsAsync();

            string blobName = $"{gameId}-{file.FileName}";
            var blobClient = containerClient.GetBlobClient(blobName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            await WriteAuditLog("ImageUploaded", gameId.ToString());

            return RedirectToAction("Index");
        }

        // ─── Game Details ────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            await WriteAuditLog("GameViewed", id.ToString());
            return View();
        }

        // ─── Add Game (POST) ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Create(GameItem game) // ← GameItem not Game
        {
            await WriteAuditLog("GameAdded", game.GameId.ToString());
            return RedirectToAction("Index");
        }

        // ─── Audit Log Helper ────────────────────────────────────────
        private async Task WriteAuditLog(string action, string referenceId)
        {
            var tableClient = new TableClient(
                _config["AzureStorage:ConnectionString"], "AuditLogs");

            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity("AuditLogs", Guid.NewGuid().ToString())
            {
                { "Action", action },
                { "ReferenceId", referenceId },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            };

            await tableClient.AddEntityAsync(entity);
        }
    }
}
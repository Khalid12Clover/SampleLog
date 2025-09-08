using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SampleLogApp.Models;

namespace SampleLogApp.Controllers
{

    public class HomeController : Controller  // Changed from ControllerBase to Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // ✅ Generate a log entry
        [HttpGet("api/home/generate-log")]
        public IActionResult GenerateLog()
        {
            try
            {
                // Ensure Logs folder exists
                var logDir = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
                if (!Directory.Exists(logDir))
                    Directory.CreateDirectory(logDir);

                // Create log file name with timestamp
                var logFile = Path.Combine(logDir, $"log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

                // Define sample log data
                var sampleLogs = new[]
                {
            new { ApplicationName = "SampleApp", Date = DateTime.Now, Error = "None", Uptime = "5h", Downtime = "0h", User = "User1", URLHit = "/home/index" },
            new { ApplicationName = "SampleApp", Date = DateTime.Now, Error = "NullReferenceException", Uptime = "3h", Downtime = "2h", User = "User2", URLHit = "/api/data" },
            new { ApplicationName = "SampleApp", Date = DateTime.Now, Error = "TimeoutException", Uptime = "4h", Downtime = "1h", User = "User3", URLHit = "/home/about" }
        };

                // Write header line
                var header = "ApplicationName\tDate\tError\tUptime\tDowntime\tUser\tURLHit\n";
                System.IO.File.WriteAllText(logFile, header);

                // Append sample log entries
                foreach (var log in sampleLogs)
                {
                    var line = $"{log.ApplicationName}\t{log.Date:yyyy-MM-dd HH:mm:ss}\t{log.Error}\t{log.Uptime}\t{log.Downtime}\t{log.User}\t{log.URLHit}\n";
                    System.IO.File.AppendAllText(logFile, line);
                }

                // Optional: Also log to ILogger
                _logger.LogInformation("Sample log file generated at {time}", DateTime.Now);

                return Ok($"✅ Log file created successfully: {Path.GetFileName(logFile)}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating log.");
                return StatusCode(500, "❌ Failed to generate log.");
            }
        }

        // ✅ Download the latest log file
        [HttpGet("api/home/download-log")]
        public IActionResult DownloadLog()
        {
            var logDir = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

            if (!Directory.Exists(logDir))
                return NotFound("❌ Log directory not found.");

            var latestLog = Directory.GetFiles(logDir)
                                     .OrderByDescending(f => f)
                                     .FirstOrDefault();

            if (latestLog == null)
                return NotFound("❌ No log file found.");

            var fileBytes = System.IO.File.ReadAllBytes(latestLog);
            return File(fileBytes, "text/plain", Path.GetFileName(latestLog));
        }

        // ✅ Render Index.cshtml
        public IActionResult Index()
        {
            return View(); // This will render Views/Home/Index.cshtml
        }

        // Optional Privacy page
        [HttpGet("privacy")]
        public IActionResult Privacy()
        {
            return new ContentResult { Content = "Privacy page", ContentType = "text/plain" };
        }

        // Error handler
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpGet("error")]
        public IActionResult Error()
        {
            return new JsonResult(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

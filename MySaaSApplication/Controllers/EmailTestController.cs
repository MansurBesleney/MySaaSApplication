using Microsoft.AspNetCore.Mvc;
using MySaaSApplication.Services.Emails;
using Volo.Abp.AspNetCore.Mvc;

namespace MySaaSApplication.Controllers;

/// <summary>
/// Test controller for testing email functionality
/// </summary>
[Route("api/test/email")]
public class EmailTestController : AbpController
{
    private readonly IEmailService _emailService;

    public EmailTestController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    /// <summary>
    /// Test SMTP connection
    /// GET: /api/test/email/connection
    /// </summary>
    [HttpGet("connection")]
    public async Task<IActionResult> TestConnection()
    {
        try
        {
            var isConnected = await _emailService.TestConnectionAsync();
            
            return Ok(new { 
                success = isConnected,
                message = isConnected ? "SMTP connection successful" : "SMTP connection failed",
                testedAt = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { 
                success = false,
                error = ex.Message,
                message = "SMTP connection test failed"
            });
        }
    }

    /// <summary>
    /// Send a test subscription reminder email
    /// POST: /api/test/email/send-reminder
    /// </summary>
    [HttpPost("send-reminder")]
    public async Task<IActionResult> SendTestReminder([FromBody] TestReminderRequest request)
    {
        try
        {
            await _emailService.SendSubscriptionExpiryReminderAsync(
                request.Email, 
                request.ClientName, 
                request.SubscriptionEnd, 
                request.DaysUntilExpiry);

            return Ok(new { 
                success = true,
                message = $"Test reminder email sent to {request.Email}",
                sentAt = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { 
                success = false,
                error = ex.Message,
                message = "Failed to send test email"
            });
        }
    }

    public class TestReminderRequest
    {
        public string Email { get; set; } = string.Empty;
        public string ClientName { get; set; } = "Test Client";
        public DateTime SubscriptionEnd { get; set; } = DateTime.UtcNow.AddDays(3);
        public int DaysUntilExpiry { get; set; } = 3;
    }
}
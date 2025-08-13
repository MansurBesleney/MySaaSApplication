using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;

namespace MySaaSApplication.Services.Emails;

public class EmailService : IEmailService, ITransientDependency
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _configuration;

    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task SendSubscriptionExpiryReminderAsync(
        string recipientEmail, 
        string clientName, 
        DateTime subscriptionEnd, 
        int daysUntilExpiry)
    {
        try
        {
            _logger.LogInformation("Sending subscription expiry reminder to {Email} for {ClientName}", recipientEmail, clientName);

            var smtpSettings = GetSmtpSettings();
            
            using var client = new SmtpClient(smtpSettings.Host, smtpSettings.Port)
            {
                EnableSsl = smtpSettings.EnableSsl,
                Credentials = new NetworkCredential(smtpSettings.Username, smtpSettings.Password)
            };

            var mailMessage = CreateReminderEmail(recipientEmail, clientName, subscriptionEnd, daysUntilExpiry, smtpSettings.FromEmail, smtpSettings.FromName);
            
            await client.SendMailAsync(mailMessage);

            _logger.LogInformation("✅ Email sent successfully to {Email} for {ClientName}", recipientEmail, clientName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to send email to {Email} for {ClientName}", recipientEmail, clientName);
            throw;
        }
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            _logger.LogInformation("Testing SMTP connection...");
            
            var smtpSettings = GetSmtpSettings();
            
            using var client = new SmtpClient(smtpSettings.Host, smtpSettings.Port)
            {
                EnableSsl = smtpSettings.EnableSsl,
                Credentials = new NetworkCredential(smtpSettings.Username, smtpSettings.Password),
                Timeout = 10000 // 10 seconds timeout
            };

            // Create a simple test message
            var testMessage = new MailMessage(
                smtpSettings.FromEmail,
                smtpSettings.FromEmail, // Send to self for testing
                "SMTP Test - SubReminder",
                "This is a test email to verify SMTP configuration is working correctly.");

            await client.SendMailAsync(testMessage);
            
            _logger.LogInformation("✅ SMTP connection test successful");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SMTP connection test failed");
            return false;
        }
    }

    private MailMessage CreateReminderEmail(string recipientEmail, string clientName, DateTime subscriptionEnd, int daysUntilExpiry, string fromEmail, string fromName)
    {
        var subject = daysUntilExpiry <= 1 
            ? $"⚠️ Your subscription expires TODAY!" 
            : $"🔔 Your subscription expires in {daysUntilExpiry} days";

        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Subscription Reminder</title>
</head>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
        <h2 style='color: #d73527;'>🔔 Subscription Reminder</h2>
        
        <p>Dear <strong>{clientName}</strong>,</p>
        
        <p>This is a friendly reminder that your subscription will expire on:</p>
        
        <div style='background-color: #f8f9fa; padding: 15px; border-left: 4px solid #d73527; margin: 20px 0;'>
            <h3 style='margin: 0; color: #d73527;'>📅 {subscriptionEnd:dddd, MMMM dd, yyyy}</h3>
            <p style='margin: 5px 0 0 0; font-size: 16px;'>
                {(daysUntilExpiry <= 1 ? "⚠️ <strong>TODAY!</strong>" : $"⏰ <strong>{daysUntilExpiry} day{(daysUntilExpiry > 1 ? "s" : "")} remaining</strong>")}
            </p>
        </div>

        <p>To ensure uninterrupted service, please renew your subscription before the expiry date.</p>
        
        <p>If you have any questions or need assistance, please contact our support team.</p>
        
        <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;'>
        
        <p style='font-size: 12px; color: #666;'>
            This is an automated reminder from SubReminder.<br>
            Generated on: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC
        </p>
    </div>
</body>
</html>";

        var mailMessage = new MailMessage(fromEmail, recipientEmail, subject, body)
        {
            IsBodyHtml = true
        };

        // Set display name for sender
        mailMessage.From = new MailAddress(fromEmail, fromName);

        return mailMessage;
    }

    private SmtpSettings GetSmtpSettings()
    {
        var settings = new SmtpSettings();
        _configuration.GetSection("Smtp").Bind(settings);
        
        if (string.IsNullOrEmpty(settings.Host))
        {
            throw new InvalidOperationException("SMTP Host is not configured. Please check your appsettings.json");
        }

        return settings;
    }

    private class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = false;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = "SubReminder";
    }
}
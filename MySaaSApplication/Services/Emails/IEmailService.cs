using System;
using System.Threading.Tasks;

namespace MySaaSApplication.Services.Emails;

/// <summary>
/// Simple email service for sending subscription reminders
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Send subscription expiry reminder email
    /// </summary>
    Task SendSubscriptionExpiryReminderAsync(
        string recipientEmail, 
        string clientName, 
        DateTime subscriptionEnd, 
        int daysUntilExpiry);

    /// <summary>
    /// Test email connectivity
    /// </summary>
    Task<bool> TestConnectionAsync();
}
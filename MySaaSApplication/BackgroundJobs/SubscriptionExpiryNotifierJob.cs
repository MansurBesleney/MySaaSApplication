using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MySaaSApplication.Entities.ReminderLogs;
using MySaaSApplication.Services.Clients;
using MySaaSApplication.Services.Dtos.ReminderLogs;
using MySaaSApplication.Services.Emails;
using MySaaSApplication.Services.ReminderLogs;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.DependencyInjection;

namespace MySaaSApplication.BackgroundJobs;

/// <summary>
/// ABP Background Worker that runs daily to send subscription expiry reminders
/// Uses ABP's QuartzBackgroundWorkerBase for better integration
/// </summary>
public class SubscriptionExpiryNotifierJob : QuartzBackgroundWorkerBase
{


    public SubscriptionExpiryNotifierJob()
    {
        // Configure the job to run daily at 9:00 AM
        JobDetail = JobBuilder.Create<SubscriptionExpiryNotifierJob>()
            .WithIdentity(nameof(SubscriptionExpiryNotifierJob))
            .Build();

        Trigger = TriggerBuilder.Create()
            .WithIdentity(nameof(SubscriptionExpiryNotifierJob))
            .WithCronSchedule("0 0 9 * * ?") // Every day at 9:00 AM
            .Build();

        ScheduleJob = async scheduler =>
        {
            if (!await scheduler.CheckExists(JobDetail.Key))
            {
                await scheduler.ScheduleJob(JobDetail, Trigger);
            }
        };
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        // Use ICachedServiceProvider for better performance and proper scoping
        var serviceProvider = ServiceProvider.GetRequiredService<ICachedServiceProvider>();
        
        // These services will be cached and reused throughout the job execution
        var clientAppService = serviceProvider.GetRequiredService<IClientAppService>();
        var reminderLogAppService = serviceProvider.GetRequiredService<IReminderLogAppService>();
        var emailService = serviceProvider.GetRequiredService<IEmailService>();

        Logger.LogInformation("🔄 Starting subscription expiry notification job...");

        // 1. Get clients expiring in 7 days
        var expiringClients = await clientAppService.GetExpiringClientsAsync(7);
        
        Logger.LogInformation("📋 Found {Count} clients with expiring subscriptions", expiringClients.Count);

        // 2. Process each client
        foreach (var client in expiringClients)
        {
            await ProcessClientAsync(client, emailService, reminderLogAppService);
        }

        Logger.LogInformation("✅ Job completed successfully");
    }

    private async Task ProcessClientAsync(
        Services.Dtos.Clients.ClientDto client,
        IEmailService emailService,
        IReminderLogAppService reminderLogAppService)
    {
        // Skip if no email
        if (string.IsNullOrWhiteSpace(client.Email))
        {
            Logger.LogWarning("⚠️ Skipping {ClientName} - no email address", client.Name);
            return;
        }

        // Check if already sent reminder today
        if (await AlreadySentTodayAsync(client.Id, reminderLogAppService))
        {
            Logger.LogInformation("⏭️ Skipping {ClientName} - already sent reminder today", client.Name);
            return;
        }

        try
        {
            // Send email
            var daysUntilExpiry = (client.SubscriptionEnd - DateTime.UtcNow).Days;
            await emailService.SendSubscriptionExpiryReminderAsync(
                client.Email, 
                client.Name, 
                client.SubscriptionEnd, 
                daysUntilExpiry);

            // Log the reminder
            await LogReminderAsync(client.Id, client.SubscriptionEnd, "Email sent successfully", reminderLogAppService);

            Logger.LogInformation("📧 Sent reminder to {ClientName} ({Email}) - expires in {Days} days", 
                client.Name, client.Email, daysUntilExpiry);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "❌ Failed to send reminder to {ClientName}", client.Name);
            await LogReminderAsync(client.Id, client.SubscriptionEnd, $"Failed: {ex.Message}", reminderLogAppService);
        }
    }

    private async Task<bool> AlreadySentTodayAsync(Guid clientId, IReminderLogAppService reminderLogAppService)
    {
        var todayReminders = await reminderLogAppService.GetByClientIdAsync(clientId);
        var today = DateTime.UtcNow.Date;
        
        return todayReminders.Any(r => r.ReminderDate.Date == today);
    }

    private async Task LogReminderAsync(Guid clientId, DateTime subscriptionEnd, string notes, IReminderLogAppService reminderLogAppService)
    {
        var reminderLog = new CreateReminderLogDto
        {
            ClientId = clientId,
            ReminderDate = DateTime.UtcNow,
            SubscriptionEnd = subscriptionEnd,
            Channel = ReminderChannels.Email,
            Notes = notes
        };

        await reminderLogAppService.CreateAsync(reminderLog);
    }
}
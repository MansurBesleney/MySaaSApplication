using System;
using System.ComponentModel.DataAnnotations;
using MySaaSApplication.Entities.Clients;
using Volo.Abp.Domain.Entities.Auditing;

namespace MySaaSApplication.Entities.ReminderLogs;

public class ReminderLog : FullAuditedEntity<Guid>
{
    public Guid ClientId { get; set; }
    
    public DateTime ReminderDate { get; set; }
    
    public DateTime SubscriptionEnd { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Channel { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Notes { get; set; }
    
    // Navigation property
    public virtual Client Client { get; set; } = null!;
    
    protected ReminderLog()
    {
        // Required for EF Core
    }
    
    public ReminderLog(
        Guid id,
        Guid clientId,
        DateTime reminderDate,
        DateTime subscriptionEnd,
        string channel,
        string? notes = null) : base(id)
    {
        ClientId = clientId;
        ReminderDate = reminderDate;
        SubscriptionEnd = subscriptionEnd;
        Channel = channel;
        Notes = notes;
    }
    
    public void UpdateNotes(string notes)
    {
        Notes = notes;
    }
}

public static class ReminderChannels
{
    public const string Email = "Email";
    public const string SMS = "SMS";
    public const string Push = "Push";
    public const string InApp = "InApp";
}
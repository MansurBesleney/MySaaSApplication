using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;

namespace MySaaSApplication.Entities.Clients;

public class Client : FullAuditedAggregateRoot<Guid>
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(256)]
    public string? Email { get; set; }
    
    public DateTime SubscriptionEnd { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Navigation property for reminder logs
    public virtual ICollection<ReminderLogs.ReminderLog> ReminderLogs { get; set; } = new List<ReminderLogs.ReminderLog>();
    
    protected Client()
    {
        // Required for EF Core
    }
    
    public Client(
        Guid id, 
        string name, 
        DateTime subscriptionEnd, 
        string? email = null, 
        bool isActive = true) : base(id)
    {
        Name = name;
        Email = email;
        SubscriptionEnd = subscriptionEnd;
        IsActive = isActive;
    }
    
    public void UpdateName(string name)
    {
        Name = name;
    }
    
    public void UpdateEmail(string email)
    {
        Email = email;
    }
    
    public void ExtendSubscription(DateTime newSubscriptionEnd)
    {
        if (newSubscriptionEnd <= SubscriptionEnd)
        {
            throw new InvalidOperationException("New subscription end date must be later than current end date.");
        }
        
        SubscriptionEnd = newSubscriptionEnd;
    }
    
    public void DeactivateClient()
    {
        IsActive = false;
    }
    
    public void ActivateClient()
    {
        IsActive = true;
    }
    
    public bool IsSubscriptionExpired()
    {
        return DateTime.UtcNow > SubscriptionEnd;
    }
    
    public bool IsSubscriptionExpiringSoon(int daysThreshold = 7)
    {
        return DateTime.UtcNow.AddDays(daysThreshold) >= SubscriptionEnd && !IsSubscriptionExpired();
    }
}
using System;
using Volo.Abp.Application.Dtos;

namespace MySaaSApplication.Services.Dtos.Clients;

public class ClientDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = string.Empty;
    
    public string? Email { get; set; }
    
    public DateTime SubscriptionEnd { get; set; }
    
    public bool IsActive { get; set; }
    
    // Computed properties for UI
    public bool IsSubscriptionExpired => DateTime.UtcNow > SubscriptionEnd;
    
    public bool IsSubscriptionExpiringSoon => DateTime.UtcNow.AddDays(7) >= SubscriptionEnd && !IsSubscriptionExpired;
    
    public int DaysUntilExpiration => (SubscriptionEnd - DateTime.UtcNow).Days;
    
    public string SubscriptionStatus => IsSubscriptionExpired ? "Expired" : 
                                       IsSubscriptionExpiringSoon ? "Expiring Soon" : "Active";
}
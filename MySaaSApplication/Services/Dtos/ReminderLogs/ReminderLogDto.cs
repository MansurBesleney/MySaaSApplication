using System;
using MySaaSApplication.Services.Dtos.Clients;
using Volo.Abp.Application.Dtos;

namespace MySaaSApplication.Services.Dtos.ReminderLogs;

public class ReminderLogDto : FullAuditedEntityDto<Guid>
{
    public Guid ClientId { get; set; }
    
    public string ClientName { get; set; } = string.Empty;
    
    public DateTime ReminderDate { get; set; }
    
    public DateTime SubscriptionEnd { get; set; }
    
    public string Channel { get; set; } = string.Empty;
    
    public string? Notes { get; set; }
    
    // Navigation property (optional, for when we need client details)
    public ClientDto? Client { get; set; }
}
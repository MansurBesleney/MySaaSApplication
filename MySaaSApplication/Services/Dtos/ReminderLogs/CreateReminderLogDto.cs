using System;
using System.ComponentModel.DataAnnotations;

namespace MySaaSApplication.Services.Dtos.ReminderLogs;

public class CreateReminderLogDto
{
    [Required]
    public Guid ClientId { get; set; }
    
    [Required]
    public DateTime ReminderDate { get; set; }
    
    [Required]
    public DateTime SubscriptionEnd { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Channel { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Notes { get; set; }
}
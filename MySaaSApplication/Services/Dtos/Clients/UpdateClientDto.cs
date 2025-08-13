using System;
using System.ComponentModel.DataAnnotations;

namespace MySaaSApplication.Services.Dtos.Clients;

public class UpdateClientDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [EmailAddress]
    [MaxLength(256)]
    public string? Email { get; set; }
    
    [Required]
    public DateTime SubscriptionEnd { get; set; }
    
    public bool IsActive { get; set; }
}
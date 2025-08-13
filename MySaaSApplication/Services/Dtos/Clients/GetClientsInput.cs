using System;
using Volo.Abp.Application.Dtos;

namespace MySaaSApplication.Services.Dtos.Clients;

public class GetClientsInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    
    public bool? IsActive { get; set; }
    
    public bool? IsExpired { get; set; }
    
    public bool? IsExpiringSoon { get; set; }
    
    public DateTime? SubscriptionEndFrom { get; set; }
    
    public DateTime? SubscriptionEndTo { get; set; }
}
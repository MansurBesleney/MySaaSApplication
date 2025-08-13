using System;
using Volo.Abp.Application.Dtos;

namespace MySaaSApplication.Services.Dtos.ReminderLogs;

public class GetReminderLogsInput : PagedAndSortedResultRequestDto
{
    public Guid? ClientId { get; set; }
    
    public string? Channel { get; set; }
    
    public DateTime? ReminderDateFrom { get; set; }
    
    public DateTime? ReminderDateTo { get; set; }
    
    public string? Filter { get; set; }
}
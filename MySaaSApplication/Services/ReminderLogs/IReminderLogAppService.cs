using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySaaSApplication.Services.Dtos.ReminderLogs;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MySaaSApplication.Services.ReminderLogs;

public interface IReminderLogAppService : IApplicationService
{
    /// <summary>
    /// Get reminder logs with filtering and paging
    /// </summary>
    Task<PagedResultDto<ReminderLogDto>> GetListAsync(GetReminderLogsInput input);
    
    /// <summary>
    /// Get reminder log by id
    /// </summary>
    Task<ReminderLogDto> GetAsync(Guid id);
    
    /// <summary>
    /// Create a new reminder log (typically called by background jobs)
    /// </summary>
    Task<ReminderLogDto> CreateAsync(CreateReminderLogDto input);
    
    /// <summary>
    /// Get reminder logs for a specific client
    /// </summary>
    Task<List<ReminderLogDto>> GetByClientIdAsync(Guid clientId);
    
    /// <summary>
    /// Get reminder statistics for a client
    /// </summary>
    Task<ReminderStatsDto> GetReminderStatsAsync(Guid clientId);
    
    /// <summary>
    /// Get recent reminder logs (last 30 days)
    /// </summary>
    Task<List<ReminderLogDto>> GetRecentRemindersAsync(int days = 30);
    
    /// <summary>
    /// Delete reminder log (soft delete)
    /// </summary>
    Task DeleteAsync(Guid id);
}

public class ReminderStatsDto
{
    public Guid ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int TotalReminders { get; set; }
    public int EmailReminders { get; set; }
    public int SmsReminders { get; set; }
    public int PushReminders { get; set; }
    public DateTime? LastReminderDate { get; set; }
    public Dictionary<string, int> RemindersByChannel { get; set; } = new();
}
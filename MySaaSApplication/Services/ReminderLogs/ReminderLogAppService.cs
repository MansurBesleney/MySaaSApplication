using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySaaSApplication.Entities.Clients;
using MySaaSApplication.Entities.ReminderLogs;
using MySaaSApplication.Services.Dtos.ReminderLogs;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MySaaSApplication.Services.ReminderLogs;

public class ReminderLogAppService : ApplicationService, IReminderLogAppService
{
    private readonly IRepository<ReminderLog, Guid> _reminderLogRepository;
    private readonly IRepository<Client, Guid> _clientRepository;

    public ReminderLogAppService(
        IRepository<ReminderLog, Guid> reminderLogRepository,
        IRepository<Client, Guid> clientRepository)
    {
        _reminderLogRepository = reminderLogRepository;
        _clientRepository = clientRepository;
    }

    public async Task<PagedResultDto<ReminderLogDto>> GetListAsync(GetReminderLogsInput input)
    {
        var query = await _reminderLogRepository.GetQueryableAsync();
        var clientQuery = await _clientRepository.GetQueryableAsync();

        var combinedQuery = from reminderLog in query
                           join client in clientQuery on reminderLog.ClientId equals client.Id
                           select new { ReminderLog = reminderLog, Client = client };

        combinedQuery = combinedQuery
            .WhereIf(input.ClientId.HasValue, x => x.ReminderLog.ClientId == input.ClientId.Value)
            .WhereIf(!input.Channel.IsNullOrWhiteSpace(), x => x.ReminderLog.Channel.Contains(input.Channel!))
            .WhereIf(input.ReminderDateFrom.HasValue, x => x.ReminderLog.ReminderDate >= input.ReminderDateFrom.Value)
            .WhereIf(input.ReminderDateTo.HasValue, x => x.ReminderLog.ReminderDate <= input.ReminderDateTo.Value)
            .WhereIf(!input.Filter.IsNullOrWhiteSpace(), x =>
                x.Client.Name.Contains(input.Filter!) ||
                (x.ReminderLog.Notes != null && x.ReminderLog.Notes.Contains(input.Filter!)));

        var totalCount = await combinedQuery.CountAsync();

        var sorting = input.Sorting;
        if (sorting.IsNullOrWhiteSpace())
        {
            sorting = nameof(ReminderLog.ReminderDate) + " desc";
        }

        var items = await combinedQuery
            .OrderBy(sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .Select(x => new ReminderLogDto
            {
                Id = x.ReminderLog.Id,
                ClientId = x.ReminderLog.ClientId,
                ClientName = x.Client.Name,
                ReminderDate = x.ReminderLog.ReminderDate,
                SubscriptionEnd = x.ReminderLog.SubscriptionEnd,
                Channel = x.ReminderLog.Channel,
                Notes = x.ReminderLog.Notes,
                CreationTime = x.ReminderLog.CreationTime,
                CreatorId = x.ReminderLog.CreatorId,
                LastModificationTime = x.ReminderLog.LastModificationTime,
                LastModifierId = x.ReminderLog.LastModifierId
            })
            .ToListAsync();

        return new PagedResultDto<ReminderLogDto>(totalCount, items);
    }

    public async Task<ReminderLogDto> GetAsync(Guid id)
    {
        var query = await _reminderLogRepository.GetQueryableAsync();
        var clientQuery = await _clientRepository.GetQueryableAsync();

        var result = await (from reminderLog in query
                           join client in clientQuery on reminderLog.ClientId equals client.Id
                           where reminderLog.Id == id
                           select new ReminderLogDto
                           {
                               Id = reminderLog.Id,
                               ClientId = reminderLog.ClientId,
                               ClientName = client.Name,
                               ReminderDate = reminderLog.ReminderDate,
                               SubscriptionEnd = reminderLog.SubscriptionEnd,
                               Channel = reminderLog.Channel,
                               Notes = reminderLog.Notes,
                               CreationTime = reminderLog.CreationTime,
                               CreatorId = reminderLog.CreatorId,
                               LastModificationTime = reminderLog.LastModificationTime,
                               LastModifierId = reminderLog.LastModifierId
                           }).FirstOrDefaultAsync();

        if (result == null)
        {
            throw new Volo.Abp.Domain.Entities.EntityNotFoundException(typeof(ReminderLog), id);
        }

        return result;
    }

    public async Task<ReminderLogDto> CreateAsync(CreateReminderLogDto input)
    {
        // Verify client exists
        var client = await _clientRepository.GetAsync(input.ClientId);

        var reminderLog = new ReminderLog(
            GuidGenerator.Create(),
            input.ClientId,
            input.ReminderDate,
            input.SubscriptionEnd,
            input.Channel,
            input.Notes
        );

        await _reminderLogRepository.InsertAsync(reminderLog);
        await CurrentUnitOfWork!.SaveChangesAsync();

        return new ReminderLogDto
        {
            Id = reminderLog.Id,
            ClientId = reminderLog.ClientId,
            ClientName = client.Name,
            ReminderDate =  reminderLog.ReminderDate,
            SubscriptionEnd = reminderLog.SubscriptionEnd,
            Channel = reminderLog.Channel,
            Notes = reminderLog.Notes,
            CreationTime = reminderLog.CreationTime,
            CreatorId = reminderLog.CreatorId
        };
    }

    public async Task<List<ReminderLogDto>> GetByClientIdAsync(Guid clientId)
    {
        var query = await _reminderLogRepository.GetQueryableAsync();
        var clientQuery = await _clientRepository.GetQueryableAsync();

        var result = await (from reminderLog in query
                           join client in clientQuery on reminderLog.ClientId equals client.Id
                           where reminderLog.ClientId == clientId
                           orderby reminderLog.ReminderDate descending
                           select new ReminderLogDto
                           {
                               Id = reminderLog.Id,
                               ClientId = reminderLog.ClientId,
                               ClientName = client.Name,
                               ReminderDate = reminderLog.ReminderDate,
                               SubscriptionEnd = reminderLog.SubscriptionEnd,
                               Channel = reminderLog.Channel,
                               Notes = reminderLog.Notes,
                               CreationTime = reminderLog.CreationTime,
                               CreatorId = reminderLog.CreatorId,
                               LastModificationTime = reminderLog.LastModificationTime,
                               LastModifierId = reminderLog.LastModifierId
                           }).ToListAsync();

        return result;
    }

    public async Task<ReminderStatsDto> GetReminderStatsAsync(Guid clientId)
    {
        var client = await _clientRepository.GetAsync(clientId);
        var query = await _reminderLogRepository.GetQueryableAsync();

        var reminderLogs = await query
            .Where(x => x.ClientId == clientId)
            .ToListAsync();

        var stats = new ReminderStatsDto
        {
            ClientId = clientId,
            ClientName = client.Name,
            TotalReminders = reminderLogs.Count,
            EmailReminders = reminderLogs.Count(x => x.Channel == ReminderChannels.Email),
            SmsReminders = reminderLogs.Count(x => x.Channel == ReminderChannels.SMS),
            PushReminders = reminderLogs.Count(x => x.Channel == ReminderChannels.Push),
            LastReminderDate = reminderLogs.Any() ? reminderLogs.Max(x => x.ReminderDate) : null,
            RemindersByChannel = reminderLogs
                .GroupBy(x => x.Channel)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        return stats;
    }

    public async Task<List<ReminderLogDto>> GetRecentRemindersAsync(int days = 30)
    {
        var query = await _reminderLogRepository.GetQueryableAsync();
        var clientQuery = await _clientRepository.GetQueryableAsync();
        var cutoffDate = DateTime.UtcNow.AddDays(-days);

        var result = await (from reminderLog in query
                           join client in clientQuery on reminderLog.ClientId equals client.Id
                           where reminderLog.ReminderDate >= cutoffDate
                           orderby reminderLog.ReminderDate descending
                           select new ReminderLogDto
                           {
                               Id = reminderLog.Id,
                               ClientId = reminderLog.ClientId,
                               ClientName = client.Name,
                               ReminderDate = reminderLog.ReminderDate,
                               SubscriptionEnd = reminderLog.SubscriptionEnd,
                               Channel = reminderLog.Channel,
                               Notes = reminderLog.Notes,
                               CreationTime = reminderLog.CreationTime,
                               CreatorId = reminderLog.CreatorId,
                               LastModificationTime = reminderLog.LastModificationTime,
                               LastModifierId = reminderLog.LastModifierId
                           })
                           .Take(100) // Limit to last 100 records
                           .ToListAsync();

        return result;
    }

    public async Task DeleteAsync(Guid id)
    {
        await _reminderLogRepository.DeleteAsync(id);
    }
}
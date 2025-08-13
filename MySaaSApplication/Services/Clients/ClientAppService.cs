using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySaaSApplication.Entities.Clients;
using MySaaSApplication.Services.Dtos.Clients;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MySaaSApplication.Services.Clients;

public class ClientAppService : CrudAppService<
    Client,
    ClientDto,
    Guid,
    GetClientsInput,
    CreateClientDto,
    UpdateClientDto>, IClientAppService
{
    public ClientAppService(IRepository<Client, Guid> repository) : base(repository)
    {
    }

    protected override async Task<IQueryable<Client>> CreateFilteredQueryAsync(GetClientsInput input)
    {
        var query = await ReadOnlyRepository.GetQueryableAsync();

        return query
            .WhereIf(!input.Filter.IsNullOrWhiteSpace(), 
                x => x.Name.Contains(input.Filter!) || 
                     (x.Email != null && x.Email.Contains(input.Filter!)))
            .WhereIf(input.IsActive.HasValue, x => x.IsActive == input.IsActive.Value)
            .WhereIf(input.IsExpired.HasValue, x => input.IsExpired.Value ? 
                DateTime.UtcNow > x.SubscriptionEnd : 
                DateTime.UtcNow <= x.SubscriptionEnd)
            .WhereIf(input.IsExpiringSoon.HasValue, x => input.IsExpiringSoon.Value ?
                DateTime.UtcNow.AddDays(7) >= x.SubscriptionEnd && DateTime.UtcNow <= x.SubscriptionEnd :
                !(DateTime.UtcNow.AddDays(7) >= x.SubscriptionEnd && DateTime.UtcNow <= x.SubscriptionEnd))
            .WhereIf(input.SubscriptionEndFrom.HasValue, x => x.SubscriptionEnd >= input.SubscriptionEndFrom.Value)
            .WhereIf(input.SubscriptionEndTo.HasValue, x => x.SubscriptionEnd <= input.SubscriptionEndTo.Value);
    }

    public override async Task<ClientDto> CreateAsync(CreateClientDto input)
    {
        var client = new Client(
            GuidGenerator.Create(),
            input.Name,
            input.SubscriptionEnd,
            input.Email,
            input.IsActive
        );

        await Repository.InsertAsync(client);
        await CurrentUnitOfWork!.SaveChangesAsync();

        return ObjectMapper.Map<Client, ClientDto>(client);
    }

    public override async Task<ClientDto> UpdateAsync(Guid id, UpdateClientDto input)
    {
        var client = await Repository.GetAsync(id);

        client.UpdateName(input.Name);
        client.UpdateEmail(input.Email);
        client.ExtendSubscription(input.SubscriptionEnd);

        if (input.IsActive != client.IsActive)
        {
            if (input.IsActive)
                client.ActivateClient();
            else
                client.DeactivateClient();
        }

        await Repository.UpdateAsync(client);
        await CurrentUnitOfWork!.SaveChangesAsync();

        return ObjectMapper.Map<Client, ClientDto>(client);
    }

    public async Task<List<ClientDto>> GetExpiringClientsAsync(int daysThreshold = 7)
    {
        var query = await Repository.GetQueryableAsync();
        var now = DateTime.UtcNow;
        var thresholdDate = now.AddDays(daysThreshold);

        var expiringClients = await query
            .Where(x => x.IsActive)
            .Where(x => x.SubscriptionEnd >= now && x.SubscriptionEnd <= thresholdDate)
            .OrderBy(x => x.SubscriptionEnd)
            .ToListAsync();

        return ObjectMapper.Map<List<Client>, List<ClientDto>>(expiringClients);
    }

    public async Task<List<ClientDto>> GetExpiredClientsAsync()
    {
        var query = await Repository.GetQueryableAsync();
        var now = DateTime.UtcNow;

        var expiredClients = await query
            .Where(x => x.IsActive)
            .Where(x => x.SubscriptionEnd < now)
            .OrderBy(x => x.SubscriptionEnd)
            .ToListAsync();

        return ObjectMapper.Map<List<Client>, List<ClientDto>>(expiredClients);
    }

    public async Task ExtendSubscriptionAsync(Guid clientId, DateTime newSubscriptionEnd)
    {
        var client = await Repository.GetAsync(clientId);
        client.ExtendSubscription(newSubscriptionEnd);
        await Repository.UpdateAsync(client);
    }

    public async Task ActivateClientAsync(Guid clientId)
    {
        var client = await Repository.GetAsync(clientId);
        client.ActivateClient();
        await Repository.UpdateAsync(client);
    }

    public async Task DeactivateClientAsync(Guid clientId)
    {
        var client = await Repository.GetAsync(clientId);
        client.DeactivateClient();
        await Repository.UpdateAsync(client);
    }

    public async Task<ClientSubscriptionStatsDto> GetSubscriptionStatsAsync()
    {
        var query = await Repository.GetQueryableAsync();
        var now = DateTime.UtcNow;
        var thresholdDate = now.AddDays(7);

        var stats = await query
            .GroupBy(x => 1)
            .Select(g => new ClientSubscriptionStatsDto
            {
                TotalClients = g.Count(),
                ActiveClients = g.Count(x => x.IsActive),
                InactiveClients = g.Count(x => !x.IsActive),
                ExpiredClients = g.Count(x => x.IsActive && x.SubscriptionEnd < now),
                ExpiringSoonClients = g.Count(x => x.IsActive && x.SubscriptionEnd >= now && x.SubscriptionEnd <= thresholdDate)
            })
            .FirstOrDefaultAsync();

        return stats ?? new ClientSubscriptionStatsDto();
    }
}
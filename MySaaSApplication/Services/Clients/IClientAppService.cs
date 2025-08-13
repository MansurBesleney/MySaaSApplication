using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySaaSApplication.Services.Dtos.Clients;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MySaaSApplication.Services.Clients;

public interface IClientAppService : ICrudAppService<
    ClientDto,
    Guid,
    GetClientsInput,
    CreateClientDto,
    UpdateClientDto>
{
    /// <summary>
    /// Get clients whose subscriptions are expiring soon (within specified days)
    /// </summary>
    Task<List<ClientDto>> GetExpiringClientsAsync(int daysThreshold = 7);
    
    /// <summary>
    /// Get expired clients (subscription end date has passed)
    /// </summary>
    Task<List<ClientDto>> GetExpiredClientsAsync();
    
    /// <summary>
    /// Extend client subscription to a new end date
    /// </summary>
    Task ExtendSubscriptionAsync(Guid clientId, DateTime newSubscriptionEnd);
    
    /// <summary>
    /// Activate a client
    /// </summary>
    Task ActivateClientAsync(Guid clientId);
    
    /// <summary>
    /// Deactivate a client
    /// </summary>
    Task DeactivateClientAsync(Guid clientId);
    
    /// <summary>
    /// Get subscription statistics
    /// </summary>
    Task<ClientSubscriptionStatsDto> GetSubscriptionStatsAsync();
}

public class ClientSubscriptionStatsDto
{
    public int TotalClients { get; set; }
    public int ActiveClients { get; set; }
    public int ExpiredClients { get; set; }
    public int ExpiringSoonClients { get; set; }
    public int InactiveClients { get; set; }
}
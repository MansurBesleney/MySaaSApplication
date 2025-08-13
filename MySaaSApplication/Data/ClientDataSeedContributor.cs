using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MySaaSApplication.Entities.Clients;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;

namespace MySaaSApplication.Data;

public class ClientDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<Client, Guid> _clientRepository;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ICurrentTenant _currentTenant;
    private readonly ILogger<ClientDataSeedContributor> _logger;

    public ClientDataSeedContributor(
        IRepository<Client, Guid> clientRepository,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant,
        ILogger<ClientDataSeedContributor> logger)
    {
        _clientRepository = clientRepository;
        _guidGenerator = guidGenerator;
        _currentTenant = currentTenant;
        _logger = logger;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        using (_currentTenant.Change(context?.TenantId))
        {
            await SeedClientsAsync();
        }
    }

    private async Task SeedClientsAsync()
    {
        // Check if we already have sample clients to avoid duplicates
        var existingClientsCount = await _clientRepository.GetCountAsync();
        if (existingClientsCount > 0)
        {
            _logger.LogInformation("Clients already exist. Skipping client data seeding.");
            return;
        }

        _logger.LogInformation("Seeding sample clients for subscription reminder testing...");

        var now = DateTime.UtcNow;
        var sampleClients = new[]
        {
            new Client(
                _guidGenerator.Create(),
                "Acme Corporation",
                now.AddDays(3), // Expires in 3 days - urgent reminder needed
                "admin@acme.com",
                true
            ),
            new Client(
                _guidGenerator.Create(),
                "TechStart Solutions",
                now.AddDays(5), // Expires in 5 days
                "billing@techstart.io",
                true
            ),
            new Client(
                _guidGenerator.Create(),
                "Global Enterprises Ltd",
                now.AddDays(7), // Expires in 7 days - standard reminder window
                "contact@globalent.com",
                true
            ),
            new Client(
                _guidGenerator.Create(),
                "Innovation Hub Inc",
                now.AddDays(10), // Expires in 10 days
                "subscriptions@innovhub.net",
                true
            ),
            new Client(
                _guidGenerator.Create(),
                "Digital Dynamics",
                now.AddDays(4), // Expires in 4 days
                null, // No email - should be handled gracefully by reminder system
                true
            )
        };

        foreach (var client in sampleClients)
        {
            await _clientRepository.InsertAsync(client);
            _logger.LogInformation(
                "Created sample client: {ClientName} (Expires: {SubscriptionEnd})", 
                client.Name, 
                client.SubscriptionEnd.ToString("yyyy-MM-dd"));
        }

        _logger.LogInformation("Successfully seeded {Count} sample clients", sampleClients.Length);
    }
}
using Volo.Abp.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace MySaaSApplication.Data;

public class MySaaSApplicationDbSchemaMigrator : ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public MySaaSApplicationDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        
        /* We intentionally resolving the MySaaSApplicationDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<MySaaSApplicationDbContext>()
            .Database
            .MigrateAsync();

    }
}

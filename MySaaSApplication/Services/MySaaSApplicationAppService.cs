using Volo.Abp.Application.Services;
using MySaaSApplication.Localization;

namespace MySaaSApplication.Services;

/* Inherit your application services from this class. */
public abstract class MySaaSApplicationAppService : ApplicationService
{
    protected MySaaSApplicationAppService()
    {
        LocalizationResource = typeof(MySaaSApplicationResource);
    }
}
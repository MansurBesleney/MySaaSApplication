using Microsoft.Extensions.Localization;
using MySaaSApplication.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace MySaaSApplication;

[Dependency(ReplaceServices = true)]
public class MySaaSApplicationBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<MySaaSApplicationResource> _localizer;

    public MySaaSApplicationBrandingProvider(IStringLocalizer<MySaaSApplicationResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
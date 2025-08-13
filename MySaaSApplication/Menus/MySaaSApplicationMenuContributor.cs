using MySaaSApplication.Permissions;
using MySaaSApplication.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.Abp.AuditLogging.Web.Navigation;
using Volo.Abp.LanguageManagement.Navigation;
using Volo.Abp.OpenIddict.Pro.Web.Menus;
using Volo.Abp.TextTemplateManagement.Web.Navigation;
using Volo.Saas.Host.Navigation;

namespace MySaaSApplication.Menus;

public class MySaaSApplicationMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private static Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<MySaaSApplicationResource>();
        context.Menu.Items.Insert(
            0,
            new ApplicationMenuItem(
                MySaaSApplicationMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fas fa-home",
                order: 0
            )
        );


        //HostDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                MySaaSApplicationMenus.HostDashboard,
                l["Menu:Dashboard"],
                "~/HostDashboard",
                icon: "fa fa-chart-line",
                order: 2
            ).RequirePermissions(MySaaSApplicationPermissions.Dashboard.Host)
        );

        //TenantDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                MySaaSApplicationMenus.TenantDashboard,
                l["Menu:Dashboard"],
                "~/Dashboard",
                icon: "fa fa-chart-line",
                order: 2
            ).RequirePermissions(MySaaSApplicationPermissions.Dashboard.Tenant)
        );
        

        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 5;
        
        context.Menu.SetSubItemOrder(SaasHostMenuNames.GroupName, 3);
        
        //Administration->OpenIddict
        administration.SetSubItemOrder(OpenIddictProMenus.GroupName, 3);

        //Administration->Language Management
        administration.SetSubItemOrder(LanguageManagementMenuNames.GroupName,4);
        
        //Administration->Text Template Management
        administration.SetSubItemOrder(TextTemplateManagementMainMenuNames.GroupName, 5);

        //Administration->Audit Logs
        administration.SetSubItemOrder(AbpAuditLoggingMainMenuNames.GroupName, 6);
        //Administration->Identity
        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 2);

        //Administration->Settings
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 7);
    
        context.Menu.AddItem(
            new ApplicationMenuItem(
                "BooksStore",
                l["Menu:MySaaSApplication"],
                icon: "fa fa-book"
            ).AddItem(
                new ApplicationMenuItem(
                    "BooksStore.Books",
                    l["Menu:Books"],
                    url: "/Books"
                ).RequirePermissions(MySaaSApplicationPermissions.Books.Default) 
            )
        );
        
        return Task.CompletedTask;
    }
}

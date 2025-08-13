using MySaaSApplication.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace MySaaSApplication.Permissions;

public class MySaaSApplicationPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(MySaaSApplicationPermissions.GroupName);


        myGroup.AddPermission(MySaaSApplicationPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);
        myGroup.AddPermission(MySaaSApplicationPermissions.Dashboard.Tenant, L("Permission:Dashboard"), MultiTenancySides.Tenant);

        var booksPermission = myGroup.AddPermission(MySaaSApplicationPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(MySaaSApplicationPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(MySaaSApplicationPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(MySaaSApplicationPermissions.Books.Delete, L("Permission:Books.Delete"));
        
        //Define your own permissions here. Example:
        //myGroup.AddPermission(MySaaSApplicationPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<MySaaSApplicationResource>(name);
    }
}

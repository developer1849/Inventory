using OpenIddict.Abstractions;
namespace Inventory.Api.Configuration;
public static class OpenIddictConfiguration
{
    public static async Task RegisterClientAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var scopeManager = scope.ServiceProvider
            .GetRequiredService<IOpenIddictScopeManager>();
        var applicationManager = scope.ServiceProvider
            .GetRequiredService<IOpenIddictApplicationManager>();
        if (await scopeManager.FindByNameAsync("inventory.access") is null)
        {
            var scopeDescriptor = new OpenIddictScopeDescriptor
            {
                Name = "inventory.access",
                DisplayName = "Access Inventory API"
            };
            scopeDescriptor.Resources.Add("inventory-api");
            await scopeManager.CreateAsync(scopeDescriptor);
        }
        const string clientId = "inventory-swagger";
        if (await applicationManager.FindByClientIdAsync(clientId) is null)
        {
            var descriptor = new OpenIddictApplicationDescriptor
            {
                ClientId = clientId,
                ClientSecret = "InventorySwagger_Secret_2026",
                DisplayName = "Inventory Swagger"
            };
            descriptor.Permissions.Add(
                OpenIddictConstants.Permissions.Endpoints.Token);
            descriptor.Permissions.Add(
                OpenIddictConstants.Permissions.GrantTypes.ClientCredentials);
            descriptor.Permissions.Add(
                OpenIddictConstants.Permissions.Prefixes.Scope + "inventory.access");
            await applicationManager.CreateAsync(descriptor);
        }
    }
}
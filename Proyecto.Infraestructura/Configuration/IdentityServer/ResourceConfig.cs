
using Duende.IdentityServer.Models;

namespace Proyecto.Infraestructura
{
    public static class ResourceConfig
    {
        public static IEnumerable<IdentityResource> IdentityResources =>
        [
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
            new(
                name: "roles",
                userClaims: ["role"],
                displayName: "Roles"
            )
        ];

        public static IEnumerable<Client> Clients =>
        [
            new()
            {
                ClientId = "client-01",
                ClientName = "Api Weather",
                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                ClientSecrets = [new Secret("secret".Sha256())],
                AllowedScopes = ["openId", "profile", "email", "roles"]
            },
            new()
            {
                ClientId = "client-02",
                ClientName = "Front React",
                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                ClientSecrets = [new Secret("secret".Sha256())],
                AllowedScopes = ["openId", "profile", "email", "roles"]
            }
        ];
    }
}

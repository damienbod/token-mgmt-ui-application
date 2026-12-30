using Open.IdentityServer;
using Open.IdentityServer.Models;

namespace Idp;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        [
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
        ];

    public static IEnumerable<ApiScope> ApiScopes =>
    [
        new ApiScope("myscope"),
        new ApiScope("myccscope")
    ];

    public static IEnumerable<ApiResource> GetApiResources()
    {
        return
        [
            new ApiResource("rs_myccscope", "Application API")
            {
                Scopes = { "myccscope" }
            },
        ];
    }

    public static IEnumerable<Client> Clients(IConfiguration configuration)
    {
        var uiUrl = configuration["UiUrl"]
            ?? throw new InvalidOperationException("UiUrl configuration is required.");
        var webOidcClientId = configuration[Consts.WebOidcClientId]
            ?? throw new InvalidOperationException($"{Consts.WebOidcClientId} configuration is required.");
        var webOidcClientSecret = configuration["WebOidcClientSecret"]
            ?? throw new InvalidOperationException("WebOidcClientSecret configuration is required.");
        var applicationClientSecret = configuration["ApplicationClientSecret"];
        if (string.IsNullOrWhiteSpace(applicationClientSecret))
        {
            throw new InvalidOperationException("ApplicationClientSecret configuration is required.");
        }

        // Interactive client using code flow + PKCE.
        return [
            new Client
            {
                ClientId = webOidcClientId,
                ClientSecrets =
                {
                    new Secret(webOidcClientSecret.Sha256())
                },
                //RequireDPoP = true,
                RequirePushedAuthorization = true,

                AllowedGrantTypes = GrantTypes.Code,
                AlwaysIncludeUserClaimsInIdToken = true,

                RedirectUris = { $"{uiUrl}/signin-oidc" },
                FrontChannelLogoutUri = $"{uiUrl}/signout-oidc",
                PostLogoutRedirectUris = { $"{uiUrl}/signout-callback-oidc" },

                AllowOfflineAccess = true,
                AllowedScopes = { "openid", "profile", "offline_access", "myscope" }
            },
            new Client
            {
                ClientId = "CC",
                ClientSecrets = { new Secret(applicationClientSecret.Sha256()) },
                AllowedGrantTypes = GrantTypes.ClientCredentials,
                AllowedScopes = { "myccscope" }
            }
        ];
    }
}

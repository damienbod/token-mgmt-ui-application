# ASP.NET Core application access token management

Managing application access tokens in an ASP.NET Core web application. Any application with or without a user can use application access tokens as long as the application can persist the tokens in a safe way.

## Setup 

An ASP.NET Core web application authenticates users using OpenID Connect. Separately, it uses the OAuth client credentials flow to obtain an application access token for the API. This flow requires a client that can keep a secret. The application token is cached in memory and sent as a bearer token to the API; it is not a delegated user token.

The identity provider registers `CC` for the `myccscope` scope, which produces tokens for the `rs_myccscope` API audience. Configure the Aspire parameters `WebOidcAuthority`, `WebOidcClientId`, `WebOidcClientSecret`, and `ApplicationClientSecret`; use strong secrets stored outside source control. The AppHost passes the same application secret to the UI and identity provider, and supplies the UI with the API's HTTPS endpoint. The interactive OIDC client remains separate from the application client.

When running projects independently, supply these same configuration keys through environment variables or another secure configuration provider. The UI also requires `ProtectedApiUrl`, and the API requires `WebOidcAuthority`.

![ASP.NET Core application access token management](https://github.com/damienbod/token-mgmt-ui-application/blob/main/images/context.png)

## Blogs in this series

- [ASP.NET Core user delegated access token management](https://damienbod.com/2025/01/15/asp-net-core-user-delegated-access-token-management/)
- [ASP.NET Core user application access token management](https://damienbod.com/2025/01/20/asp-net-core-user-application-access-token-management/)
- [ASP.NET Core delegated OAuth Token Exchange access token management](https://damienbod.com/2025/02/10/asp-net-core-delegated-oauth-token-exchange-access-token-management/)
- [ASP.NET Core delegated Microsoft OBO access token management (Entra only)](https://damienbod.com/2025/03/25/asp-net-core-delegated-microsoft-obo-access-token-management-entra-only/)

## History

- 2026-12-30 .NET 11
- 2026-10-09 Updated packages
- 2026-06-07 Updated packages
- 2025-12-01 .NET 10
- 2025-09-27 Updates packages
- 2025-08-01 Updates packages

## Links

https://learn.microsoft.com/en-us/aspnet/core/security/authentication/social/additional-claims

https://github.com/dotnet/aspnetcore/issues/8175

https://www.epochconverter.com/

## Standards

[JSON Web Token (JWT)](https://datatracker.ietf.org/doc/html/rfc7519)

[Best Current Practice for OAuth 2.0 Security](https://datatracker.ietf.org/doc/rfc9700/)

[The OAuth 2.0 Authorization Framework](https://datatracker.ietf.org/doc/html/rfc6749)

[OAuth 2.0 Demonstrating Proof of Possession DPoP](https://datatracker.ietf.org/doc/html/rfc9449)

[OAuth 2.0 JWT-Secured Authorization Request (JAR) RFC 9101](https://datatracker.ietf.org/doc/rfc9101/)

[OAuth 2.0 Mutual-TLS Client Authentication and Certificate-Bound Access Tokens](https://datatracker.ietf.org/doc/html/rfc8705)

[OpenID Connect 1.0](https://openid.net/specs/openid-connect-core-1_0-final.html)

[Microsoft identity platform and OAuth 2.0 On-Behalf-Of flow](/azure/active-directory/develop/v2-oauth2-on-behalf-of-flow)

[OAuth 2.0 Token Exchange](https://datatracker.ietf.org/doc/html/rfc8693)

[JSON Web Token (JWT) Profile for OAuth 2.0 Access Tokens](https://datatracker.ietf.org/doc/html/rfc9068)

[HTTP Semantics RFC 9110](https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.2)

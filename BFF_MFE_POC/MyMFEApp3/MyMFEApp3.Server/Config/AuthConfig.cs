using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace MyMFEApp3.Server.Config
{
    public static class AuthConfig
    {
        public static void AddMyAPIAuth(this IServiceCollection services, ConfigurationManager configuration)
        {
            var cookieName = "MfeApp3";

            var identityProvider = configuration["IdentityProvider"];
            var authority = configuration[$"{identityProvider}:Authority"];
            var audience = configuration[$"{identityProvider}:Audience"];
            var clientId = configuration[$"{identityProvider}:ClientId"];
            var clientSecret = configuration[$"{identityProvider}:ClientSecret"];

            services
            // Configure ASP.NET Authentication
            .AddAuthentication(options =>
            {
                options.DefaultScheme = "Cookies";
                options.DefaultChallengeScheme = "oidc";
                options.DefaultSignOutScheme = "oidc";
            })
            .AddJwtBearer(options =>
            {
                options.UseSecurityTokenValidators = true;
                options.Authority = authority;
                options.Audience = audience;
                options.Configuration = new OpenIdConnectConfiguration();
            })
            // Configure ASP.NET Cookie Authentication
            .AddCookie("Cookies", options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = false;
                options.Cookie.Name = cookieName;
                // When the value is Strict the cookie will only be sent along with "same-site" requests.
                options.Cookie.SameSite = SameSiteMode.Strict;
            })
            //// Configure OpenID Connect
            .AddOpenIdConnect("oidc", options =>
            {
                options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
                options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;

                options.Authority = authority;
                options.ClientId = clientId;
                options.ClientSecret = clientSecret;

                options.CallbackPath = "/signin-oidc";
                options.SignedOutCallbackPath = "/signout-callback-oidc";

                options.ResponseType = OpenIdConnectResponseType.Code;
                options.ResponseMode = OpenIdConnectResponseMode.Query;

                // Go to the user info endpoint to retrieve additional claims after creating an identity from the id_token
                options.UsePkce = true;
                options.MapInboundClaims = false;
                options.GetClaimsFromUserInfoEndpoint = true;

                // Store access and refresh tokens in the authentication cookie
                options.SaveTokens = true;

                // request scopes
                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("profile");
                options.Scope.Add("api");

                // request refresh token
                options.Scope.Add("offline_access");

                options.TokenValidationParameters = new()
                {
                    NameClaimType = "name",
                    RoleClaimType = "role"
                };

                options.Events = new Microsoft.AspNetCore.Authentication.OpenIdConnect.OpenIdConnectEvents
                {
                    OnTokenValidated = async n =>
                    {

                        if (!string.IsNullOrWhiteSpace(n.TokenEndpointResponse?.AccessToken))
                        {
                            var log = n.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                            log.LogDebug("User access token: {AccessToken}", n.TokenEndpointResponse?.AccessToken);
                        }
                        await Task.CompletedTask;
                    },

                    OnRedirectToIdentityProviderForSignOut = (context) =>
                    {
                        // Set PlusAuth logout endpoint
                        var logoutUri = $"{authority}/oidc/logout?client_id={clientId}";

                        var postLogoutUri = context.Properties.RedirectUri;
                        if (!string.IsNullOrEmpty(postLogoutUri))
                        {
                            if (postLogoutUri.StartsWith("/"))
                            {
                                postLogoutUri = context.Request.Scheme + "://" + context.Request.Host + context.Request.PathBase + postLogoutUri;
                            }
                            // Return index page after logout
                            logoutUri += $"&post_logout_redirect_uri={Uri.EscapeDataString(postLogoutUri)}";
                        }

                        context.Response.Redirect(logoutUri);
                        context.HandleResponse();

                        return Task.CompletedTask;
                    }
                };
            })
            ;
        }
    }
}

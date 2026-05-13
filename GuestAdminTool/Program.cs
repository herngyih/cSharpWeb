using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using GuestAdminTool.Services;

using GraphServiceClient = Microsoft.Graph.GraphServiceClient;
using DelegateAuthenticationProvider = Microsoft.Graph.DelegateAuthenticationProvider;

var builder = WebApplication.CreateBuilder(args);

// Authentication + Microsoft Identity
builder.Services
    .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
    .EnableTokenAcquisitionToCallDownstreamApi(new[] { "User.Read" })
    .AddInMemoryTokenCaches();

// Microsoft Graph client
builder.Services.AddScoped<GraphServiceClient>(provider =>
{
    var tokenAcquisition = provider.GetRequiredService<ITokenAcquisition>();

    return new GraphServiceClient(
        new DelegateAuthenticationProvider(async request =>
        {
            var token = await tokenAcquisition
                .GetAccessTokenForUserAsync(new[] { "User.Read" });

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    token);
        }));
});

builder.Services.AddAuthorization();
builder.Services.AddScoped<GraphUserService>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Home page
app.MapGet("/", (HttpContext context) =>
{
    var isAuthenticated =
        context.User.Identity?.IsAuthenticated ?? false;

    if (!isAuthenticated)
    {
        return Results.Content("""
            <h1>GuestAdminTool</h1>

            <p>You are not signed in.</p>

            <a href="/login">Login with Microsoft</a>
            """,
            "text/html");
    }

    return Results.Content($"""
        <h1>GuestAdminTool</h1>

        <p>Welcome {context.User.Identity?.Name}</p>

        <ul>
            <li><a href="/me">My Profile</a></li>
            <li><a href="/logout">Logout</a></li>
        </ul>
        """,
        "text/html");
});

// Explicit login endpoint
app.MapGet("/login", async (HttpContext context) =>
{
    await context.ChallengeAsync(
        OpenIdConnectDefaults.AuthenticationScheme,
        new AuthenticationProperties
        {
            RedirectUri = "/"
        });
});

// Logout endpoint
app.MapGet("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    await context.SignOutAsync(
        OpenIdConnectDefaults.AuthenticationScheme);
});

// Existing Graph endpoint
// app.MapGet("/me", async (GraphServiceClient graphClient) =>
// {
//     var me = await graphClient.Me.Request().GetAsync();

//     return Results.Ok(new
//     {
//         me.DisplayName,
//         me.UserPrincipalName
//     });
// })
// .RequireAuthorization();

app.MapGet("/me", async (GraphUserService graphUserService) =>
{
    var me = await graphUserService.GetMeAsync();

    return Results.Ok(me);
})
.RequireAuthorization();

app.Run();
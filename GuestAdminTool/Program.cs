using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using GraphServiceClient = Microsoft.Graph.GraphServiceClient;
using DelegateAuthenticationProvider = Microsoft.Graph.DelegateAuthenticationProvider;

var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

// Auth
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
    .EnableTokenAcquisitionToCallDownstreamApi(new[] { "User.Read" })
    .AddInMemoryTokenCaches();



// Graph client (manual, stable)
builder.Services.AddScoped<GraphServiceClient>(provider =>
{
    var tokenAcquisition = provider.GetRequiredService<ITokenAcquisition>();

    return new GraphServiceClient(new DelegateAuthenticationProvider(async request =>
    {
        var token = await tokenAcquisition.GetAccessTokenForUserAsync(new[] { "User.Read" });
        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }));
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "App running");

app.MapGet("/me", async (GraphServiceClient graphClient) =>
{
    var me = await graphClient.Me.Request().GetAsync();

    return Results.Ok(new
    {
        me.DisplayName,
        me.UserPrincipalName
    });
}).RequireAuthorization();

app.Run();
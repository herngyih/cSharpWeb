using Azure.Identity;
using Microsoft.Graph;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var config = builder.Configuration;

        var tenantId = config["AzureAd:TenantId"];
        var clientId = config["AzureAd:ClientId"];
        var clientSecret = config["AzureAd:ClientSecret"];

        var credential = new ClientSecretCredential(
            tenantId,
            clientId,
            clientSecret
        );

        var graphClient = new GraphServiceClient(credential);

        var app = builder.Build();

        app.MapGet("/users", async () =>
        {
            var users = await graphClient.Users
                .GetAsync(requestConfig =>
                {
                    requestConfig.QueryParameters.Select =
                        new[] { "id", "displayName", "userPrincipalName" };
                    requestConfig.QueryParameters.Top = 10;
                });

            return Results.Ok(users?.Value);
        });

        app.Run();
    }
}

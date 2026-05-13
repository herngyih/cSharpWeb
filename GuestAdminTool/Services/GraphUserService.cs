using Microsoft.Identity.Web;

using GraphServiceClient = Microsoft.Graph.GraphServiceClient;

namespace GuestAdminTool.Services;

public class GraphUserService
{
    private readonly GraphServiceClient _graphClient;

    public GraphUserService(GraphServiceClient graphClient)
    {
        _graphClient = graphClient;
    }

    public async Task<object> GetMeAsync()
    {
        var me = await _graphClient.Me.Request().GetAsync();

        return new
        {
            me.DisplayName,
            me.UserPrincipalName
        };
    }
}
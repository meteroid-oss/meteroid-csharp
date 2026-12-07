// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class OauthAppsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"active\":false,\"client_id\":\"sample\",\"client_secret_hint\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"o_auth_app_id_67\",\"name\":\"sample\",\"redirect_uris\":[\"sample\"],\"scopes\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.OauthApps.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/oauth-apps" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"active\":false,\"client_id\":\"sample\",\"client_secret_hint\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"o_auth_app_id_47\",\"name\":\"sample\",\"redirect_uris\":[\"sample\"],\"scopes\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"client_secret\":\"sample\"}"
        );
        await mock.Client.OauthApps.CreateAsync(PerseidMock.Decode<global::Meteroid.Models.CreateOAuthApp>("{}"));
        Assert.Equal(new[] { "POST /api/v2/oauth-apps" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"active\":false,\"client_id\":\"sample\",\"client_secret_hint\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"o_auth_app_id_47\",\"name\":\"sample\",\"redirect_uris\":[\"sample\"],\"scopes\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.OauthApps.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/oauth-apps/id" }, mock.Requests);
    }

    [Fact]
    public async Task Delete()
    {
        using var mock = new PerseidMock(204, null, "");
        await mock.Client.OauthApps.DeleteAsync("id");
        Assert.Equal(new[] { "DELETE /api/v2/oauth-apps/id" }, mock.Requests);
    }

    [Fact]
    public async Task RotateSecret()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"client_secret\":\"sample\",\"client_secret_hint\":\"sample\"}"
        );
        await mock.Client.OauthApps.RotateSecretAsync("id");
        Assert.Equal(new[] { "POST /api/v2/oauth-apps/id/rotate-secret" }, mock.Requests);
    }
}

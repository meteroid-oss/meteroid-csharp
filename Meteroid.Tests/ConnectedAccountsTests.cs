// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class ConnectedAccountsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"connected_organization\":\"organization_id_9\",\"connected_tenant\":\"tenant_id_39\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"connected_account_id_90\",\"invitation\":{\"country\":\"country_code_95\",\"email\":\"alice@example.com\",\"organization_name\":\"sample\"},\"metadata\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"onboarding_completed_at\":\"2024-03-15T10:30:45.123+02:00\",\"onboarding_mode\":\"full\",\"platform_customer\":{\"id\":\"customer_id_12\",\"name\":\"sample\"},\"revoked_at\":\"2023-12-31T23:59:59.999-05:30\",\"status\":\"suspended\",\"type\":\"express\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.ConnectedAccounts.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/connected-accounts" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"connected_organization\":\"organization_id_35\",\"connected_tenant\":\"tenant_id_0\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"connected_account_id_44\",\"invitation\":{\"country\":\"country_code_78\",\"email\":\"alice@example.com\",\"organization_name\":\"sample\"},\"metadata\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"onboarding_completed_at\":\"2023-12-31T23:59:59.999-05:30\",\"onboarding_mode\":\"express\",\"platform_customer\":{\"id\":\"customer_id_5\",\"name\":\"sample\"},\"revoked_at\":\"2024-03-15T10:30:45.123+02:00\",\"status\":\"active\",\"type\":\"standard\",\"onboarding_link\":{\"expires_at\":\"2024-03-15T10:30:45.123+02:00\",\"url\":\"sample\"}}"
        );
        await mock.Client.ConnectedAccounts.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateConnectedAccount>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/connected-accounts" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"connected_organization\":\"organization_id_35\",\"connected_tenant\":\"tenant_id_0\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"connected_account_id_44\",\"invitation\":{\"country\":\"country_code_78\",\"email\":\"alice@example.com\",\"organization_name\":\"sample\"},\"metadata\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"onboarding_completed_at\":\"2023-12-31T23:59:59.999-05:30\",\"onboarding_mode\":\"express\",\"platform_customer\":{\"id\":\"customer_id_5\",\"name\":\"sample\"},\"revoked_at\":\"2024-03-15T10:30:45.123+02:00\",\"status\":\"active\",\"type\":\"standard\"}"
        );
        await mock.Client.ConnectedAccounts.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/connected-accounts/id" }, mock.Requests);
    }

    [Fact]
    public async Task Disconnect()
    {
        using var mock = new PerseidMock(204, null, "");
        await mock.Client.ConnectedAccounts.DisconnectAsync("id");
        Assert.Equal(new[] { "DELETE /api/v2/connected-accounts/id" }, mock.Requests);
    }

    [Fact]
    public async Task CreateOnboardingLink()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"expires_at\":\"2023-12-31T23:59:59.999-05:30\",\"url\":\"sample\"}"
        );
        await mock.Client.ConnectedAccounts.CreateOnboardingLinkAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.CreateOnboardingLink>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/connected-accounts/id/onboarding-links" }, mock.Requests);
    }
}

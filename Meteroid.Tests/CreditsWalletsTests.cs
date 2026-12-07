// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CreditsWalletsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"credit_on_account\":9007199254740993,\"denies_at_zero\":false,\"low_balance_thresholds\":[-9007199254740993],\"subscription_credit\":[{\"credit_on_account\":9007199254740993,\"subscription\":{\"id\":\"subscription_id_80\"}}],\"upcoming_credit\":-9007199254740993,\"usage_at_zero\":\"follow_plan\",\"usage_only_credit\":-9007199254740993}]}"
        );
        await mock.Client.Credits.Wallets.ListAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/wallets" }, mock.Requests);
    }

    [Fact]
    public async Task Check()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"allowed\":false,\"as_of\":\"2024-03-15T10:30:45.123+02:00\",\"balance\":-9007199254740993,\"denies_at_zero\":false,\"exhausted\":true,\"lag_ms\":-9007199254740993}"
        );
        await mock.Client.Credits.Wallets.CheckAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/wallets/check" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"credit_on_account\":9007199254740993,\"denies_at_zero\":true,\"low_balance_thresholds\":[-9007199254740993],\"subscription_credit\":[{\"credit_on_account\":-9007199254740993,\"subscription\":{\"id\":\"subscription_id_62\"}}],\"upcoming_credit\":-9007199254740993,\"usage_at_zero\":\"follow_plan\",\"usage_only_credit\":-9007199254740993}"
        );
        await mock.Client.Credits.Wallets.RetrieveAsync("id_or_external_id", "wallet");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/wallets/wallet" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"credit_on_account\":9007199254740993,\"denies_at_zero\":true,\"low_balance_thresholds\":[-9007199254740993],\"subscription_credit\":[{\"credit_on_account\":-9007199254740993,\"subscription\":{\"id\":\"subscription_id_62\"}}],\"upcoming_credit\":-9007199254740993,\"usage_at_zero\":\"follow_plan\",\"usage_only_credit\":-9007199254740993}"
        );
        await mock.Client.Credits.Wallets.UpdateAsync(
            "id_or_external_id",
            "wallet",
            PerseidMock.Decode<global::Meteroid.Models.UpdateWallet>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/customers/id_or_external_id/wallets/wallet" }, mock.Requests);
    }
}

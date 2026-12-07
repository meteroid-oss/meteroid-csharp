// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CancellationFlowTests
{
    [Fact]
    public async Task AcceptOffer()
    {
        using var mock = new PerseidMock(200, "application/json", "{}");
        await mock.Client.CancellationFlow.AcceptOfferAsync("id");
        Assert.Equal(new[] { "POST /api/v2/cancellation-sessions/id/accept" }, mock.Requests);
    }

    [Fact]
    public async Task Confirm()
    {
        using var mock = new PerseidMock(200, "application/json", "{\"effective_date\":\"1999-12-31\"}");
        await mock.Client.CancellationFlow.ConfirmAsync("id");
        Assert.Equal(new[] { "POST /api/v2/cancellation-sessions/id/confirm" }, mock.Requests);
    }

    [Fact]
    public async Task SubmitReason()
    {
        using var mock = new PerseidMock(200, "application/json", "{}");
        await mock.Client.CancellationFlow.SubmitReasonAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.CancellationReasonInput>("{\"reason\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/cancellation-sessions/id/reason" }, mock.Requests);
    }

    [Fact]
    public async Task RetrieveSettings()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"enabled\":false,\"offer_cooldown_days\":123456789}"
        );
        await mock.Client.CancellationFlow.RetrieveSettingsAsync();
        Assert.Equal(new[] { "GET /api/v2/retention-settings" }, mock.Requests);
    }

    [Fact]
    public async Task UpdateSettings()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"enabled\":false,\"offer_cooldown_days\":123456789}"
        );
        await mock.Client.CancellationFlow.UpdateSettingsAsync(
            PerseidMock.Decode<global::Meteroid.Models.UpdateRetentionSettings>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/retention-settings" }, mock.Requests);
    }

    [Fact]
    public async Task Start()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"enabled\":false,\"reasons\":[{\"id\":\"sample\",\"label\":\"sample\"}]}"
        );
        await mock.Client.CancellationFlow.StartAsync("id_or_external_id");
        Assert.Equal(new[] { "POST /api/v2/subscriptions/id_or_external_id/cancellation-flow" }, mock.Requests);
    }
}

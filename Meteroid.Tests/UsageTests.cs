// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class UsageTests
{
    [Fact]
    public async Task RetrieveUnattributed()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"from\":\"2023-12-31T23:59:59.999-05:30\",\"metrics\":[{\"from\":\"2023-12-31T23:59:59.999-05:30\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_88\"},\"name\":\"sample\",\"quantity\":\"12345.6789\",\"subscriptions\":[{\"id\":\"subscription_id_91\"}],\"to\":\"2024-03-15T10:30:45.123+02:00\"}],\"to\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Usage.RetrieveUnattributedAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/usage/unattributed" }, mock.Requests);
    }

    [Fact]
    public async Task RetrieveForSubscription()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"from\":\"2024-03-15T10:30:45.123+02:00\",\"metrics\":[{\"groups\":[{\"dimensions\":{\"alpha\":\"sample\"},\"quantity\":\"-0.000123\"}],\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_97\"},\"name\":\"sample\",\"quantity\":\"-0.000123\"}],\"to\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Usage.RetrieveForSubscriptionAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/subscriptions/id_or_external_id/usage" }, mock.Requests);
    }

    [Fact]
    public async Task Estimate()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"complete\":false,\"computed_at\":\"2024-03-15T10:30:45.123+02:00\",\"metrics\":[{\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_95\"},\"name\":\"sample\"}],\"timestamp\":\"2024-03-15T10:30:45.123+02:00\",\"totals\":[{\"amount_decimal\":\"12345.6789\"}]}"
        );
        await mock.Client.Usage.EstimateAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.EstimateUsage>("{\"code\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/subscriptions/id_or_external_id/usage/estimate" }, mock.Requests);
    }
}

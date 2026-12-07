// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class WebhooksDeliveriesTests
{
    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"attempts\":-2147483648,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"endpoint\":\"webhook_endpoint_id_44\",\"event\":\"event_id_47\",\"event_type\":\"sample\",\"id\":\"webhook_delivery_id_13\",\"manual\":true,\"status\":\"in_flight\"}"
        );
        await mock.Client.Webhooks.Deliveries.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/webhooks/deliveries/id" }, mock.Requests);
    }

    [Fact]
    public async Task Resend()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"attempts\":-2147483648,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"endpoint\":\"webhook_endpoint_id_44\",\"event\":\"event_id_47\",\"event_type\":\"sample\",\"id\":\"webhook_delivery_id_13\",\"manual\":true,\"status\":\"in_flight\"}"
        );
        await mock.Client.Webhooks.Deliveries.ResendAsync("id");
        Assert.Equal(new[] { "POST /api/v2/webhooks/deliveries/id/resend" }, mock.Requests);
    }
}

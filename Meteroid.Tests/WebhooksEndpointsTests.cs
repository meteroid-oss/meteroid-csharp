// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class WebhooksEndpointsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"consecutive_failures\":2147483647,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"disabled\":true,\"event_types\":[\"plan.published\"],\"headers\":[{\"name\":\"sample\",\"sensitive\":true,\"set\":true}],\"id\":\"webhook_endpoint_id_39\",\"max_in_flight\":-2147483648,\"needs_setup\":false,\"url\":\"sample\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Webhooks.Endpoints.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/webhooks/endpoints" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"consecutive_failures\":123456789,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"disabled\":false,\"event_types\":[\"wallet.auto_top_up_cap_reached\"],\"headers\":[{\"name\":\"sample\",\"sensitive\":false,\"set\":false}],\"id\":\"webhook_endpoint_id_1\",\"max_in_flight\":-2147483648,\"needs_setup\":false,\"url\":\"sample\",\"secret\":\"sample\"}"
        );
        await mock.Client.Webhooks.Endpoints.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateWebhookEndpoint>("{\"url\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/webhooks/endpoints" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"consecutive_failures\":123456789,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"disabled\":false,\"event_types\":[\"wallet.auto_top_up_cap_reached\"],\"headers\":[{\"name\":\"sample\",\"sensitive\":false,\"set\":false}],\"id\":\"webhook_endpoint_id_1\",\"max_in_flight\":-2147483648,\"needs_setup\":false,\"url\":\"sample\"}"
        );
        await mock.Client.Webhooks.Endpoints.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/webhooks/endpoints/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"consecutive_failures\":123456789,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"disabled\":false,\"event_types\":[\"wallet.auto_top_up_cap_reached\"],\"headers\":[{\"name\":\"sample\",\"sensitive\":false,\"set\":false}],\"id\":\"webhook_endpoint_id_1\",\"max_in_flight\":-2147483648,\"needs_setup\":false,\"url\":\"sample\"}"
        );
        await mock.Client.Webhooks.Endpoints.UpdateAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateWebhookEndpoint>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/webhooks/endpoints/id" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"consecutive_failures\":123456789,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"disabled\":false,\"event_types\":[\"wallet.auto_top_up_cap_reached\"],\"headers\":[{\"name\":\"sample\",\"sensitive\":false,\"set\":false}],\"id\":\"webhook_endpoint_id_1\",\"max_in_flight\":-2147483648,\"needs_setup\":false,\"url\":\"sample\"}"
        );
        await mock.Client.Webhooks.Endpoints.ArchiveAsync("id");
        Assert.Equal(new[] { "POST /api/v2/webhooks/endpoints/id/archive" }, mock.Requests);
    }

    [Fact]
    public async Task ListDeliveries()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"attempts\":-123456789,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"endpoint\":\"webhook_endpoint_id_90\",\"event\":\"event_id_67\",\"event_type\":\"sample\",\"id\":\"webhook_delivery_id_78\",\"manual\":false,\"status\":\"succeeded\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Webhooks.Endpoints.ListDeliveriesAsync("id");
        Assert.Equal(new[] { "GET /api/v2/webhooks/endpoints/id/deliveries" }, mock.Requests);
    }

    [Fact]
    public async Task RotateSecret()
    {
        using var mock = new PerseidMock(200, "application/json", "{\"secret\":\"sample\"}");
        await mock.Client.Webhooks.Endpoints.RotateSecretAsync("id");
        Assert.Equal(new[] { "POST /api/v2/webhooks/endpoints/id/rotate-secret" }, mock.Requests);
    }

    [Fact]
    public async Task RetrieveSecret()
    {
        using var mock = new PerseidMock(200, "application/json", "{\"secret\":\"sample\"}");
        await mock.Client.Webhooks.Endpoints.RetrieveSecretAsync("id");
        Assert.Equal(new[] { "GET /api/v2/webhooks/endpoints/id/secret" }, mock.Requests);
    }

    [Fact]
    public async Task Test()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"attempts\":-2147483648,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"endpoint\":\"webhook_endpoint_id_44\",\"event\":\"event_id_47\",\"event_type\":\"sample\",\"id\":\"webhook_delivery_id_13\",\"manual\":true,\"status\":\"in_flight\"}"
        );
        await mock.Client.Webhooks.Endpoints.TestAsync("id");
        Assert.Equal(new[] { "POST /api/v2/webhooks/endpoints/id/test" }, mock.Requests);
    }
}

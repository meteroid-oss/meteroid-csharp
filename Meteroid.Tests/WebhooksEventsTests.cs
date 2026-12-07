// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class WebhooksEventsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"type\":\"addon.archived\",\"api_version\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"data\":{\"archived\":false,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"entitlements\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"effect\":\"raise_to\",\"feature\":\"sample\",\"id\":\"entitlement_id_9\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"plan\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_35\",\"name\":\"sample\",\"self_serviceable\":false},\"id\":\"event_id_90\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Webhooks.Events.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/webhooks/events" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"type\":\"addon.archived\",\"api_version\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"data\":{\"archived\":true,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"entitlements\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"raise_to\",\"feature\":\"sample\",\"id\":\"entitlement_id_12\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"feature\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_73\",\"name\":\"sample\",\"self_serviceable\":true},\"id\":\"event_id_44\"}"
        );
        await mock.Client.Webhooks.Events.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/webhooks/events/id" }, mock.Requests);
    }
}

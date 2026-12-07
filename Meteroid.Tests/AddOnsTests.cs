// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class AddOnsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"entitlements\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"raise_to\",\"feature\":\"sample\",\"id\":\"entitlement_id_94\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"feature_everyone\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_78\",\"name\":\"sample\",\"self_serviceable\":false}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.AddOns.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/add-ons" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"entitlements\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_13\",\"name\":\"sample\",\"self_serviceable\":true}"
        );
        await mock.Client.AddOns.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateAddOn>(
                "{\"charge\":{\"product\":\"sample\"},\"name\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/add-ons" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"entitlements\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_13\",\"name\":\"sample\",\"self_serviceable\":true}"
        );
        await mock.Client.AddOns.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/add-ons/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"entitlements\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_13\",\"name\":\"sample\",\"self_serviceable\":true}"
        );
        await mock.Client.AddOns.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateAddOn>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/add-ons/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"entitlements\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_13\",\"name\":\"sample\",\"self_serviceable\":true}"
        );
        await mock.Client.AddOns.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/add-ons/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"charge\":{\"product\":\"sample\"},\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"entitlements\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"add_on_id_13\",\"name\":\"sample\",\"self_serviceable\":true}"
        );
        await mock.Client.AddOns.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/add-ons/id_or_code/unarchive" }, mock.Requests);
    }
}

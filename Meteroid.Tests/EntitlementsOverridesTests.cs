// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class EntitlementsOverridesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"effect\":\"cap_at\",\"feature\":\"sample\",\"id\":\"entitlement_id_78\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Entitlements.Overrides.ListAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/entitlement-overrides" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"cap_at\",\"feature\":\"sample\",\"id\":\"entitlement_id_13\",\"level\":\"customer\",\"owner\":{\"id\":\"sample\",\"type\":\"plan\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}"
        );
        await mock.Client.Entitlements.Overrides.CreateAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.CreateEntitlementOverride>(
                "{\"feature\":\"sample\",\"value\":{\"type\":\"on\"}}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/entitlement-overrides" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"cap_at\",\"feature\":\"sample\",\"id\":\"entitlement_id_13\",\"level\":\"customer\",\"owner\":{\"id\":\"sample\",\"type\":\"plan\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}"
        );
        await mock.Client.Entitlements.Overrides.RetrieveAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/entitlement-overrides/id" }, mock.Requests);
    }

    [Fact]
    public async Task Delete()
    {
        using var mock = new PerseidMock(204, null, "");
        await mock.Client.Entitlements.Overrides.DeleteAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "DELETE /api/v2/customers/id_or_external_id/entitlement-overrides/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"cap_at\",\"feature\":\"sample\",\"id\":\"entitlement_id_13\",\"level\":\"customer\",\"owner\":{\"id\":\"sample\",\"type\":\"plan\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}"
        );
        await mock.Client.Entitlements.Overrides.UpdateAsync(
            "id_or_external_id",
            "id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateEntitlementOverride>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/customers/id_or_external_id/entitlement-overrides/id" }, mock.Requests);
    }
}

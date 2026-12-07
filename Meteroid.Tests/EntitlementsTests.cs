// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class EntitlementsTests
{
    [Fact]
    public async Task ListForCustomer()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"attributes_ignored\":[\"sample\"],\"entitlements\":[{\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_84\"},\"included_by\":\"customer\",\"levels\":[{\"level\":\"resource_type\",\"primary\":true}],\"name\":\"sample\",\"type\":\"value\"}],\"etag\":\"sample\",\"warnings\":[\"sample\"]}"
        );
        await mock.Client.Entitlements.ListForCustomerAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/entitlements" }, mock.Requests);
    }

    [Fact]
    public async Task Check()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"allowed\":false,\"as_of\":\"2024-03-15T10:30:45.123+02:00\",\"attributes_ignored\":[\"sample\"],\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_95\"},\"in_overage\":true,\"levels\":[{\"allowed\":true,\"in_overage\":true,\"level\":\"customer\",\"near_limit\":false,\"primary\":false}],\"near_limit\":false,\"usage_source\":\"live\",\"warnings\":[\"sample\"]}"
        );
        await mock.Client.Entitlements.CheckAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.CheckEntitlement>("{\"feature\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/entitlements/check" }, mock.Requests);
    }

    [Fact]
    public async Task RetrieveForCustomer()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_19\"},\"included_by\":\"customer\",\"levels\":[{\"level\":\"resource_type\",\"primary\":false}],\"name\":\"sample\",\"type\":\"limit\",\"warnings\":[\"sample\"]}"
        );
        await mock.Client.Entitlements.RetrieveForCustomerAsync("id_or_external_id", "feature");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/entitlements/feature" }, mock.Requests);
    }

    [Fact]
    public async Task CheckByQuery()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"allowed\":false,\"as_of\":\"2024-03-15T10:30:45.123+02:00\",\"attributes_ignored\":[\"sample\"],\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_95\"},\"in_overage\":true,\"levels\":[{\"allowed\":true,\"in_overage\":true,\"level\":\"customer\",\"near_limit\":false,\"primary\":false}],\"near_limit\":false,\"usage_source\":\"live\",\"warnings\":[\"sample\"]}"
        );
        await mock.Client.Entitlements.CheckByQueryAsync("id_or_external_id", "feature");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/entitlements/feature/check" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"cap_at\",\"feature\":\"sample\",\"id\":\"entitlement_id_13\",\"level\":\"customer\",\"owner\":{\"id\":\"sample\",\"type\":\"plan\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}"
        );
        await mock.Client.Entitlements.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/entitlements/id" }, mock.Requests);
    }

    [Fact]
    public async Task ListHistory()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"effect\":\"cap_at\",\"feature\":\"sample\",\"id\":\"entitlement_id_78\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Entitlements.ListHistoryAsync("id");
        Assert.Equal(new[] { "GET /api/v2/entitlements/id/history" }, mock.Requests);
    }

    [Fact]
    public async Task ListForSubscription()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_41\"},\"level\":\"customer\",\"name\":\"sample\",\"type\":\"limit\"}]}"
        );
        await mock.Client.Entitlements.ListForSubscriptionAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/subscriptions/id_or_external_id/entitlements" }, mock.Requests);
    }

    [Fact]
    public async Task RetrieveForSubscription()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_41\"},\"level\":\"customer\",\"name\":\"sample\",\"type\":\"limit\"}]}"
        );
        await mock.Client.Entitlements.RetrieveForSubscriptionAsync("id_or_external_id", "feature");
        Assert.Equal(new[] { "GET /api/v2/subscriptions/id_or_external_id/entitlements/feature" }, mock.Requests);
    }
}

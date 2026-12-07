// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class FeaturesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"raise_to\",\"feature\":\"sample\",\"id\":\"entitlement_id_94\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"feature_everyone\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_47\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Features.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/features" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_99\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Features.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateFeature>(
                "{\"code\":\"sample\",\"name\":\"sample\",\"type\":{\"type\":\"boolean\"}}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/features" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_99\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Features.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/features/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_99\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Features.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateFeature>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/features/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_99\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Features.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/features/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Disable()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_99\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Features.DisableAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/features/id_or_code/disable" }, mock.Requests);
    }

    [Fact]
    public async Task Enable()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_99\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Features.EnableAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/features/id_or_code/enable" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"defaults\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_58\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"quote\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"on\"}}],\"id\":\"feature_id_99\",\"name\":\"sample\",\"status\":\"disabled\",\"type\":{\"type\":\"boolean\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Features.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/features/id_or_code/unarchive" }, mock.Requests);
    }
}

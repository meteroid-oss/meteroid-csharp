// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CustomPropertyDefinitionsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"config\":{},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"display_order\":2147483647,\"entity_type\":\"feature\",\"id\":\"custom_property_definition_id_47\",\"key\":\"sample\",\"name\":\"sample\",\"required\":false,\"type\":\"date\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.CustomPropertyDefinitions.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/custom-property-definitions" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"config\":{},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"display_order\":-123456789,\"entity_type\":\"invoice\",\"id\":\"custom_property_definition_id_99\",\"key\":\"sample\",\"name\":\"sample\",\"required\":true,\"type\":\"date\"}"
        );
        await mock.Client.CustomPropertyDefinitions.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateCustomPropertyDefinition>(
                "{\"entity_type\":\"subscription\",\"key\":\"sample\",\"name\":\"sample\",\"type\":\"email\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/custom-property-definitions" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"config\":{},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"display_order\":-123456789,\"entity_type\":\"invoice\",\"id\":\"custom_property_definition_id_99\",\"key\":\"sample\",\"name\":\"sample\",\"required\":true,\"type\":\"date\"}"
        );
        await mock.Client.CustomPropertyDefinitions.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/custom-property-definitions/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"config\":{},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"display_order\":-123456789,\"entity_type\":\"invoice\",\"id\":\"custom_property_definition_id_99\",\"key\":\"sample\",\"name\":\"sample\",\"required\":true,\"type\":\"date\"}"
        );
        await mock.Client.CustomPropertyDefinitions.UpdateAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateCustomPropertyDefinition>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/custom-property-definitions/id" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"config\":{},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"display_order\":-123456789,\"entity_type\":\"invoice\",\"id\":\"custom_property_definition_id_99\",\"key\":\"sample\",\"name\":\"sample\",\"required\":true,\"type\":\"date\"}"
        );
        await mock.Client.CustomPropertyDefinitions.ArchiveAsync("id");
        Assert.Equal(new[] { "POST /api/v2/custom-property-definitions/id/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"config\":{},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"display_order\":-123456789,\"entity_type\":\"invoice\",\"id\":\"custom_property_definition_id_99\",\"key\":\"sample\",\"name\":\"sample\",\"required\":true,\"type\":\"date\"}"
        );
        await mock.Client.CustomPropertyDefinitions.UnarchiveAsync("id");
        Assert.Equal(new[] { "POST /api/v2/custom-property-definitions/id/unarchive" }, mock.Requests);
    }
}

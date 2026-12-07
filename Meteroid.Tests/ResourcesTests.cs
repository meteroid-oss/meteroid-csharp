// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class ResourcesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"attributes\":{\"alpha\":\"sample\"},\"id\":\"resource_id_2\",\"key\":\"sample\",\"type\":{\"code\":\"sample\",\"id\":\"resource_type_id_60\"}}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Resources.ListAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/resources" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":\"sample\"},\"id\":\"resource_id_79\",\"key\":\"sample\",\"type\":{\"code\":\"sample\",\"id\":\"resource_type_id_24\"}}"
        );
        await mock.Client.Resources.RetrieveAsync("id_or_external_id", "type", "key");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/resources/type/key" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":\"sample\"},\"id\":\"resource_id_79\",\"key\":\"sample\",\"type\":{\"code\":\"sample\",\"id\":\"resource_type_id_24\"}}"
        );
        await mock.Client.Resources.UpdateAsync(
            "id_or_external_id",
            "type",
            "key",
            PerseidMock.Decode<global::Meteroid.Models.PutResource>("{}")
        );
        Assert.Equal(new[] { "PUT /api/v2/customers/id_or_external_id/resources/type/key" }, mock.Requests);
    }

    [Fact]
    public async Task Delete()
    {
        using var mock = new PerseidMock(204, null, "");
        await mock.Client.Resources.DeleteAsync("id_or_external_id", "type", "key");
        Assert.Equal(new[] { "DELETE /api/v2/customers/id_or_external_id/resources/type/key" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":\"sample\"},\"id\":\"resource_id_79\",\"key\":\"sample\",\"type\":{\"code\":\"sample\",\"id\":\"resource_type_id_24\"}}"
        );
        await mock.Client.Resources.ArchiveAsync("id_or_external_id", "type", "key");
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/resources/type/key/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":\"sample\"},\"id\":\"resource_id_79\",\"key\":\"sample\",\"type\":{\"code\":\"sample\",\"id\":\"resource_type_id_24\"}}"
        );
        await mock.Client.Resources.UnarchiveAsync("id_or_external_id", "type", "key");
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/resources/type/key/unarchive" }, mock.Requests);
    }
}

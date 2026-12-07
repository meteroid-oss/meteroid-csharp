// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class ResourceTypesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"attributes\":{\"alpha\":[\"sample\"]},\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"resource_type_id_0\",\"keys\":[\"sample\"],\"name\":\"sample\",\"plural_name\":\"sample\"}]}"
        );
        await mock.Client.ResourceTypes.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/resource-types" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":[\"sample\"]},\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"resource_type_id_90\",\"keys\":[\"sample\"],\"name\":\"sample\",\"plural_name\":\"sample\"}"
        );
        await mock.Client.ResourceTypes.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateResourceType>(
                "{\"code\":\"sample\",\"keys\":[\"sample\"],\"name\":\"sample\",\"plural_name\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/resource-types" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":[\"sample\"]},\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"resource_type_id_90\",\"keys\":[\"sample\"],\"name\":\"sample\",\"plural_name\":\"sample\"}"
        );
        await mock.Client.ResourceTypes.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/resource-types/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":[\"sample\"]},\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"resource_type_id_90\",\"keys\":[\"sample\"],\"name\":\"sample\",\"plural_name\":\"sample\"}"
        );
        await mock.Client.ResourceTypes.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateResourceType>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/resource-types/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":[\"sample\"]},\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"resource_type_id_90\",\"keys\":[\"sample\"],\"name\":\"sample\",\"plural_name\":\"sample\"}"
        );
        await mock.Client.ResourceTypes.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/resource-types/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"attributes\":{\"alpha\":[\"sample\"]},\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"resource_type_id_90\",\"keys\":[\"sample\"],\"name\":\"sample\",\"plural_name\":\"sample\"}"
        );
        await mock.Client.ResourceTypes.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/resource-types/id_or_code/unarchive" }, mock.Requests);
    }
}

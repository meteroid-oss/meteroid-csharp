// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class ProductFamiliesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"product_family_id_90\",\"name\":\"sample\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.ProductFamilies.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/product-families" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"product_family_id_44\",\"name\":\"sample\"}"
        );
        await mock.Client.ProductFamilies.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateProductFamily>("{\"name\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/product-families" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"product_family_id_44\",\"name\":\"sample\"}"
        );
        await mock.Client.ProductFamilies.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/product-families/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"product_family_id_44\",\"name\":\"sample\"}"
        );
        await mock.Client.ProductFamilies.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateProductFamily>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/product-families/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"product_family_id_44\",\"name\":\"sample\"}"
        );
        await mock.Client.ProductFamilies.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/product-families/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"product_family_id_44\",\"name\":\"sample\"}"
        );
        await mock.Client.ProductFamilies.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/product-families/id_or_code/unarchive" }, mock.Requests);
    }
}

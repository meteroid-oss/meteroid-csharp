// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class ProductsEntitlementsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_53\",\"name\":\"sample\"},\"value\":{\"type\":\"BOOLEAN\",\"enabled\":false}}]}"
        );
        await mock.Client.Products.Entitlements.ListAsync("product_id");
        Assert.Equal(new[] { "GET /api/v1/products/product_id/entitlements" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"effect\":\"RAISE_TO\",\"feature_id\":\"feature_id_67\",\"id\":\"entitlement_id_0\",\"level\":\"FEATURE\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":{\"type\":\"BOOLEAN\",\"enabled\":true}}]}"
        );
        await mock.Client.Products.Entitlements.CreateAsync(
            "product_id",
            PerseidMock.Decode<global::Meteroid.Models.CreateEntitlementsRequest>(
                "{\"entitlements\":[{\"feature_id\":\"feature_id_2\",\"value\":{\"type\":\"BOOLEAN\",\"enabled\":true}}]}"
            )
        );
        Assert.Equal(new[] { "POST /api/v1/products/product_id/entitlements" }, mock.Requests);
    }
}

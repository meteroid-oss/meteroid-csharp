// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class PricingPagesTests
{
    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"cards\":[{\"free\":false,\"hide_price\":true,\"highlights\":[\"sample\"],\"name\":\"sample\",\"options\":[\"sample\"],\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_49\"},\"popular\":false,\"sales_led\":false}],\"currencies\":[\"sample\"],\"currency\":\"sample\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_95\"},\"name\":\"sample\",\"options\":[{\"alias\":\"sample\",\"name\":\"sample\"}]}"
        );
        await mock.Client.PricingPages.RetrieveAsync("family");
        Assert.Equal(new[] { "GET /api/v2/pricing-pages/family" }, mock.Requests);
    }
}

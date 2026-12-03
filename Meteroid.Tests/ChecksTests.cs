// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class ChecksTests
{
    [Fact]
    public async Task CheckEntitlement()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"allowed\":false,\"as_of\":\"2024-03-15T10:30:45.123+02:00\",\"attributes_ignored\":[\"sample\"],\"exact\":true,\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_29\"},\"has_access\":true,\"in_overage\":true,\"lag_ms\":-9007199254740993,\"levels\":[{\"allowed\":false,\"in_overage\":false,\"near_limit\":true,\"path\":\"sample\"}],\"limits\":[{\"behavior\":\"SOFT\",\"has_access\":true,\"limit\":\"12345.6789\",\"remaining\":\"12345.6789\",\"usage_limit_id\":\"usage_limit_id_1\",\"used\":\"-0.000123\"}],\"near_limit\":false,\"reason\":\"USAGE_UNAVAILABLE\",\"usage_source\":\"read\",\"warnings\":[\"sample\"]}"
        );
        await mock.Client.Checks.CheckEntitlementAsync("id_or_alias", "feature_id_or_code");
        Assert.Equal(
            new[] { "GET /api/v1/customers/id_or_alias/entitlements/feature_id_or_code/check" },
            mock.Requests
        );
    }
}

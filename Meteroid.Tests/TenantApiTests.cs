// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class TenantApiTests
{
    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"available_currencies\":[\"sample\"],\"currency\":\"sample\",\"environment\":\"staging\",\"id\":\"tenant_id_44\",\"livemode\":false,\"name\":\"sample\"}"
        );
        await mock.Client.TenantApi.RetrieveAsync();
        Assert.Equal(new[] { "GET /api/v2/tenant" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"available_currencies\":[\"sample\"],\"currency\":\"sample\",\"environment\":\"staging\",\"id\":\"tenant_id_44\",\"livemode\":false,\"name\":\"sample\"}"
        );
        await mock.Client.TenantApi.UpdateAsync(PerseidMock.Decode<global::Meteroid.Models.UpdateTenant>("{}"));
        Assert.Equal(new[] { "PATCH /api/v2/tenant" }, mock.Requests);
    }
}

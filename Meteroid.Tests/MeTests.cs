// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class MeTests
{
    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"instance\":{\"edition\":\"oss\"},\"key\":{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"api_token_id_5\",\"kind\":\"secret_key\",\"name\":\"sample\"},\"organization\":{\"id\":\"organization_id_56\",\"name\":\"sample\"},\"tenant\":{\"currency\":\"sample\",\"environment\":\"development\",\"id\":\"tenant_id_30\",\"livemode\":true,\"name\":\"sample\"}}"
        );
        await mock.Client.Me.RetrieveAsync();
        Assert.Equal(new[] { "GET /api/v2/me" }, mock.Requests);
    }
}

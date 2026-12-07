// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class FeatureRequestsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_20\",\"name\":\"sample\"},\"id\":\"sample\",\"items\":[{\"type\":\"feature\",\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_56\"},\"id\":\"sample\"}],\"message\":\"sample\",\"source\":\"client\",\"status\":\"declined\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.FeatureRequests.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/feature-requests" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_5\",\"name\":\"sample\"},\"id\":\"sample\",\"items\":[{\"type\":\"feature\",\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_25\"},\"id\":\"sample\"}],\"message\":\"sample\",\"source\":\"api\",\"status\":\"open\"}"
        );
        await mock.Client.FeatureRequests.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateFeatureRequest>(
                "{\"customer\":\"sample\",\"items\":[{\"type\":\"feature\",\"feature\":\"sample\"}]}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/feature-requests" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_5\",\"name\":\"sample\"},\"id\":\"sample\",\"items\":[{\"type\":\"feature\",\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_25\"},\"id\":\"sample\"}],\"message\":\"sample\",\"source\":\"api\",\"status\":\"open\"}"
        );
        await mock.Client.FeatureRequests.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/feature-requests/id" }, mock.Requests);
    }

    [Fact]
    public async Task Accept()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_5\",\"name\":\"sample\"},\"id\":\"sample\",\"items\":[{\"type\":\"feature\",\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_25\"},\"id\":\"sample\"}],\"message\":\"sample\",\"source\":\"api\",\"status\":\"open\"}"
        );
        await mock.Client.FeatureRequests.AcceptAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.AcceptFeatureRequest>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/feature-requests/id/accept" }, mock.Requests);
    }

    [Fact]
    public async Task Decline()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_5\",\"name\":\"sample\"},\"id\":\"sample\",\"items\":[{\"type\":\"feature\",\"feature\":{\"code\":\"sample\",\"id\":\"feature_id_25\"},\"id\":\"sample\"}],\"message\":\"sample\",\"source\":\"api\",\"status\":\"open\"}"
        );
        await mock.Client.FeatureRequests.DeclineAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.DeclineFeatureRequest>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/feature-requests/id/decline" }, mock.Requests);
    }
}

// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CreditsGrantsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"amount\":-9007199254740993,\"applies_to\":\"usage\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effective_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"credit_grant_id_21\",\"kind\":\"included\",\"kind_label\":\"sample\",\"priority\":-2147483648,\"products\":[{\"code\":\"sample\",\"id\":\"product_id_65\"}],\"reason\":\"sample\",\"remaining\":-9007199254740993,\"source\":\"overpayment\",\"status\":\"active\",\"type\":\"paid\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Credits.Grants.ListAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/credit-grants" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount\":-9007199254740993,\"applies_to\":\"all\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effective_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"credit_grant_id_17\",\"kind\":\"prepaid\",\"kind_label\":\"sample\",\"priority\":123456789,\"products\":[{\"code\":\"sample\",\"id\":\"product_id_48\"}],\"reason\":\"sample\",\"remaining\":9007199254740993,\"source\":\"adjustment\",\"status\":\"active\",\"type\":\"paid\"}"
        );
        await mock.Client.Credits.Grants.RetrieveAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/credit-grants/id" }, mock.Requests);
    }
}

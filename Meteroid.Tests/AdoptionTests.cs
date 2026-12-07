// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class AdoptionTests
{
    [Fact]
    public async Task ListAccounts()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"created_at\":\"sample\",\"customer\":\"customer_id_67\",\"days_stuck\":123456789,\"motion\":\"sample\",\"mrr\":{\"amount\":9007199254740993,\"currency\":\"sample\"},\"name\":\"sample\",\"status\":\"sample\",\"unpaid\":{\"amount\":-9007199254740993,\"currency\":\"sample\"}}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Adoption.ListAccountsAsync();
        Assert.Equal(new[] { "GET /api/v2/adoption/accounts" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activated_step\":\"sample\",\"definition_version\":123456789,\"milestones\":[{\"applicable\":false,\"code\":\"sample\",\"kind\":\"sample\",\"name\":\"sample\",\"outside_definition\":true,\"required\":true}]}"
        );
        await mock.Client.Adoption.RetrieveAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/adoption" }, mock.Requests);
    }

    [Fact]
    public async Task ReportMilestone()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"code\":\"sample\",\"created\":true,\"reached_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Adoption.ReportMilestoneAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.ReportMilestone>("{\"code\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/milestones" }, mock.Requests);
    }

    [Fact]
    public async Task DeleteMilestone()
    {
        using var mock = new PerseidMock(204, null, "");
        await mock.Client.Adoption.DeleteMilestoneAsync("id_or_external_id", "code");
        Assert.Equal(new[] { "DELETE /api/v2/customers/id_or_external_id/milestones/code" }, mock.Requests);
    }
}

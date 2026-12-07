// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CancellationFlowRetentionReasonsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"archived_at\":\"2023-12-31T23:59:59.999-05:30\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"retention_reason_id_90\",\"label\":\"sample\",\"offer\":\"retention_offer_id_0\",\"position\":2147483647,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}]}"
        );
        await mock.Client.CancellationFlow.RetentionReasons.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/retention-reasons" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"retention_reason_id_44\",\"label\":\"sample\",\"offer\":\"retention_offer_id_90\",\"position\":-123456789,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionReasons.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateRetentionReason>("{\"label\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/retention-reasons" }, mock.Requests);
    }

    [Fact]
    public async Task Reorder()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"archived_at\":\"2023-12-31T23:59:59.999-05:30\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"retention_reason_id_90\",\"label\":\"sample\",\"offer\":\"retention_offer_id_0\",\"position\":2147483647,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}]}"
        );
        await mock.Client.CancellationFlow.RetentionReasons.ReorderAsync(
            PerseidMock.Decode<global::Meteroid.Models.ReorderRetentionReasons>("{\"ids\":[\"sample\"]}")
        );
        Assert.Equal(new[] { "POST /api/v2/retention-reasons/reorder" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"retention_reason_id_44\",\"label\":\"sample\",\"offer\":\"retention_offer_id_90\",\"position\":-123456789,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionReasons.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/retention-reasons/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"retention_reason_id_44\",\"label\":\"sample\",\"offer\":\"retention_offer_id_90\",\"position\":-123456789,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionReasons.UpdateAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateRetentionReason>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/retention-reasons/id" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"retention_reason_id_44\",\"label\":\"sample\",\"offer\":\"retention_offer_id_90\",\"position\":-123456789,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionReasons.ArchiveAsync("id");
        Assert.Equal(new[] { "POST /api/v2/retention-reasons/id/archive" }, mock.Requests);
    }
}

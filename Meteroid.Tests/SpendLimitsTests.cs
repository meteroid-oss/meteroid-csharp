// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class SpendLimitsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"action\":\"stop\",\"amount\":-9007199254740993,\"archived\":true,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"id\":\"spend_limit_id_25\",\"notify_customer\":false,\"set_by\":\"customer\",\"status\":\"reached\",\"threshold_percents\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"version\":2147483647}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.SpendLimits.ListAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/spend-limits" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"action\":\"stop\",\"amount\":9007199254740993,\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"id\":\"spend_limit_id_40\",\"notify_customer\":false,\"set_by\":\"customer\",\"status\":\"reached\",\"threshold_percents\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"version\":-2147483648}"
        );
        await mock.Client.SpendLimits.CreateAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.CreateSpendLimit>(
                "{\"amount\":9007199254740993,\"currency\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/spend-limits" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"action\":\"stop\",\"amount\":9007199254740993,\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"id\":\"spend_limit_id_40\",\"notify_customer\":false,\"set_by\":\"customer\",\"status\":\"reached\",\"threshold_percents\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"version\":-2147483648}"
        );
        await mock.Client.SpendLimits.RetrieveAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/spend-limits/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"action\":\"stop\",\"amount\":9007199254740993,\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"id\":\"spend_limit_id_40\",\"notify_customer\":false,\"set_by\":\"customer\",\"status\":\"reached\",\"threshold_percents\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"version\":-2147483648}"
        );
        await mock.Client.SpendLimits.UpdateAsync(
            "id_or_external_id",
            "id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateSpendLimit>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/customers/id_or_external_id/spend-limits/id" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"action\":\"stop\",\"amount\":9007199254740993,\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"id\":\"spend_limit_id_40\",\"notify_customer\":false,\"set_by\":\"customer\",\"status\":\"reached\",\"threshold_percents\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"version\":-2147483648}"
        );
        await mock.Client.SpendLimits.ArchiveAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/spend-limits/id/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"action\":\"stop\",\"amount\":9007199254740993,\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"id\":\"spend_limit_id_40\",\"notify_customer\":false,\"set_by\":\"customer\",\"status\":\"reached\",\"threshold_percents\":[\"sample\"],\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"version\":-2147483648}"
        );
        await mock.Client.SpendLimits.UnarchiveAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/spend-limits/id/unarchive" }, mock.Requests);
    }
}

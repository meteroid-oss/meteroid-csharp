// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class RateCardsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"denomination\":\"credit_unit\",\"dimensions\":[\"sample\"],\"id\":\"rate_card_id_78\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_67\"},\"name\":\"sample\",\"on_unmatched\":\"ignore\",\"unit_size\":\"-0.000123\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.RateCards.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/rate-cards" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"denomination\":\"credit_unit\",\"dimensions\":[\"sample\"],\"id\":\"rate_card_id_13\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_50\"},\"name\":\"sample\",\"on_unmatched\":\"hold\",\"unit_size\":\"-0.000123\",\"at\":\"2024-02-29\",\"rates\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}],\"scheduled\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}]}"
        );
        await mock.Client.RateCards.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateRateCard>(
                "{\"code\":\"sample\",\"dimensions\":[\"sample\"],\"metric\":\"sample\",\"name\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/rate-cards" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"denomination\":\"credit_unit\",\"dimensions\":[\"sample\"],\"id\":\"rate_card_id_13\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_50\"},\"name\":\"sample\",\"on_unmatched\":\"hold\",\"unit_size\":\"-0.000123\",\"at\":\"2024-02-29\",\"rates\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}],\"scheduled\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}]}"
        );
        await mock.Client.RateCards.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/rate-cards/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"denomination\":\"credit_unit\",\"dimensions\":[\"sample\"],\"id\":\"rate_card_id_13\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_50\"},\"name\":\"sample\",\"on_unmatched\":\"hold\",\"unit_size\":\"-0.000123\",\"at\":\"2024-02-29\",\"rates\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}],\"scheduled\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}]}"
        );
        await mock.Client.RateCards.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateRateCard>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/rate-cards/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"denomination\":\"credit_unit\",\"dimensions\":[\"sample\"],\"id\":\"rate_card_id_13\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_50\"},\"name\":\"sample\",\"on_unmatched\":\"hold\",\"unit_size\":\"-0.000123\",\"at\":\"2024-02-29\",\"rates\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}],\"scheduled\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}]}"
        );
        await mock.Client.RateCards.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/rate-cards/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task ListChanges()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"actor\":{\"type\":\"user\"},\"id\":\"entity_activity_id_2\",\"kind\":\"created\",\"occurred_at\":\"2023-12-31T23:59:59.999-05:30\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.RateCards.ListChangesAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/rate-cards/id_or_code/changes" }, mock.Requests);
    }

    [Fact]
    public async Task UpdateRates()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"inserted\":-9007199254740993,\"rate_card\":{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"denomination\":\"money\",\"dimensions\":[\"sample\"],\"id\":\"rate_card_id_32\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_66\"},\"name\":\"sample\",\"on_unmatched\":\"hold\",\"unit_size\":\"-0.000123\",\"at\":\"2024-02-29\",\"rates\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}],\"scheduled\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}]},\"removed\":-9007199254740993,\"replaced\":9007199254740993,\"unchanged\":-9007199254740993}"
        );
        await mock.Client.RateCards.UpdateRatesAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.SetRates>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/rate-cards/id_or_code/rates" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"denomination\":\"credit_unit\",\"dimensions\":[\"sample\"],\"id\":\"rate_card_id_13\",\"metric\":{\"code\":\"sample\",\"id\":\"billable_metric_id_50\"},\"name\":\"sample\",\"on_unmatched\":\"hold\",\"unit_size\":\"-0.000123\",\"at\":\"2024-02-29\",\"rates\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}],\"scheduled\":[{\"effective_from\":\"2024-02-29\",\"key\":[\"sample\"]}]}"
        );
        await mock.Client.RateCards.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/rate-cards/id_or_code/unarchive" }, mock.Requests);
    }
}

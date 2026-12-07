// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class RolloutsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"counts\":{\"applied\":-9007199254740993,\"blocked\":-9007199254740993,\"changed\":-9007199254740993,\"failed\":-9007199254740993,\"left_out\":-9007199254740993,\"notices_sent\":9007199254740993,\"preparing\":9007199254740993,\"ready\":9007199254740993,\"sales_led\":9007199254740993,\"self_serve\":-9007199254740993,\"superseded\":9007199254740993,\"to_review\":-9007199254740993,\"total\":-9007199254740993,\"withdrawn\":-9007199254740993,\"written\":9007199254740993},\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currencies\":[\"sample\"],\"id\":\"sample\",\"kind\":\"indexation\",\"name\":\"sample\",\"retire_source\":false,\"revision\":-2147483648,\"settings\":{\"contract_cap\":\"contract_uplift\",\"delay_months\":-2147483648,\"negotiated\":\"list\",\"notice_days\":-2147483648,\"notify\":false,\"ramp\":false,\"review_days\":123456789,\"review_default\":\"accept\",\"sales_led\":\"automatic\"},\"source_plan\":{\"code\":\"sample\",\"id\":\"plan_id_2\"},\"source_versions\":[2147483647],\"status\":\"draft\",\"totals\":[{\"after_monthly_amount\":-9007199254740993,\"before_monthly_amount\":9007199254740993,\"currency\":\"sample\",\"subscriptions\":9007199254740993}]}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Rollouts.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/rollouts" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"counts\":{\"applied\":-9007199254740993,\"blocked\":-9007199254740993,\"changed\":9007199254740993,\"failed\":9007199254740993,\"left_out\":-9007199254740993,\"notices_sent\":9007199254740993,\"preparing\":9007199254740993,\"ready\":-9007199254740993,\"sales_led\":-9007199254740993,\"self_serve\":-9007199254740993,\"superseded\":-9007199254740993,\"to_review\":-9007199254740993,\"total\":-9007199254740993,\"withdrawn\":-9007199254740993,\"written\":-9007199254740993},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currencies\":[\"sample\"],\"id\":\"sample\",\"kind\":\"indexation\",\"name\":\"sample\",\"retire_source\":false,\"revision\":2147483647,\"settings\":{\"contract_cap\":\"contract_uplift\",\"delay_months\":2147483647,\"negotiated\":\"keep_discount\",\"notice_days\":2147483647,\"notify\":false,\"ramp\":false,\"review_days\":2147483647,\"review_default\":\"keep\",\"sales_led\":\"automatic\"},\"source_plan\":{\"code\":\"sample\",\"id\":\"plan_id_40\"},\"source_versions\":[-2147483648],\"status\":\"scheduled\",\"totals\":[{\"after_monthly_amount\":-9007199254740993,\"before_monthly_amount\":9007199254740993,\"currency\":\"sample\",\"subscriptions\":9007199254740993}]}"
        );
        await mock.Client.Rollouts.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateRollout>(
                "{\"kind\":\"plan_move\",\"name\":\"sample\",\"source_plan\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/rollouts" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"counts\":{\"applied\":-9007199254740993,\"blocked\":-9007199254740993,\"changed\":9007199254740993,\"failed\":9007199254740993,\"left_out\":-9007199254740993,\"notices_sent\":9007199254740993,\"preparing\":9007199254740993,\"ready\":-9007199254740993,\"sales_led\":-9007199254740993,\"self_serve\":-9007199254740993,\"superseded\":-9007199254740993,\"to_review\":-9007199254740993,\"total\":-9007199254740993,\"withdrawn\":-9007199254740993,\"written\":-9007199254740993},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currencies\":[\"sample\"],\"id\":\"sample\",\"kind\":\"indexation\",\"name\":\"sample\",\"retire_source\":false,\"revision\":2147483647,\"settings\":{\"contract_cap\":\"contract_uplift\",\"delay_months\":2147483647,\"negotiated\":\"keep_discount\",\"notice_days\":2147483647,\"notify\":false,\"ramp\":false,\"review_days\":2147483647,\"review_default\":\"keep\",\"sales_led\":\"automatic\"},\"source_plan\":{\"code\":\"sample\",\"id\":\"plan_id_40\"},\"source_versions\":[-2147483648],\"status\":\"scheduled\",\"totals\":[{\"after_monthly_amount\":-9007199254740993,\"before_monthly_amount\":9007199254740993,\"currency\":\"sample\",\"subscriptions\":9007199254740993}]}"
        );
        await mock.Client.Rollouts.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/rollouts/id" }, mock.Requests);
    }

    [Fact]
    public async Task Cancel()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"counts\":{\"applied\":-9007199254740993,\"blocked\":-9007199254740993,\"changed\":9007199254740993,\"failed\":9007199254740993,\"left_out\":-9007199254740993,\"notices_sent\":9007199254740993,\"preparing\":9007199254740993,\"ready\":-9007199254740993,\"sales_led\":-9007199254740993,\"self_serve\":-9007199254740993,\"superseded\":-9007199254740993,\"to_review\":-9007199254740993,\"total\":-9007199254740993,\"withdrawn\":-9007199254740993,\"written\":-9007199254740993},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currencies\":[\"sample\"],\"id\":\"sample\",\"kind\":\"indexation\",\"name\":\"sample\",\"retire_source\":false,\"revision\":2147483647,\"settings\":{\"contract_cap\":\"contract_uplift\",\"delay_months\":2147483647,\"negotiated\":\"keep_discount\",\"notice_days\":2147483647,\"notify\":false,\"ramp\":false,\"review_days\":2147483647,\"review_default\":\"keep\",\"sales_led\":\"automatic\"},\"source_plan\":{\"code\":\"sample\",\"id\":\"plan_id_40\"},\"source_versions\":[-2147483648],\"status\":\"scheduled\",\"totals\":[{\"after_monthly_amount\":-9007199254740993,\"before_monthly_amount\":9007199254740993,\"currency\":\"sample\",\"subscriptions\":9007199254740993}]}"
        );
        await mock.Client.Rollouts.CancelAsync("id", PerseidMock.Decode<global::Meteroid.Models.CancelRollout>("{}"));
        Assert.Equal(new[] { "POST /api/v2/rollouts/id/cancel" }, mock.Requests);
    }

    [Fact]
    public async Task Schedule()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"counts\":{\"applied\":-9007199254740993,\"blocked\":-9007199254740993,\"changed\":9007199254740993,\"failed\":9007199254740993,\"left_out\":-9007199254740993,\"notices_sent\":9007199254740993,\"preparing\":9007199254740993,\"ready\":-9007199254740993,\"sales_led\":-9007199254740993,\"self_serve\":-9007199254740993,\"superseded\":-9007199254740993,\"to_review\":-9007199254740993,\"total\":-9007199254740993,\"withdrawn\":-9007199254740993,\"written\":-9007199254740993},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currencies\":[\"sample\"],\"id\":\"sample\",\"kind\":\"indexation\",\"name\":\"sample\",\"retire_source\":false,\"revision\":2147483647,\"settings\":{\"contract_cap\":\"contract_uplift\",\"delay_months\":2147483647,\"negotiated\":\"keep_discount\",\"notice_days\":2147483647,\"notify\":false,\"ramp\":false,\"review_days\":2147483647,\"review_default\":\"keep\",\"sales_led\":\"automatic\"},\"source_plan\":{\"code\":\"sample\",\"id\":\"plan_id_40\"},\"source_versions\":[-2147483648],\"status\":\"scheduled\",\"totals\":[{\"after_monthly_amount\":-9007199254740993,\"before_monthly_amount\":9007199254740993,\"currency\":\"sample\",\"subscriptions\":9007199254740993}]}"
        );
        await mock.Client.Rollouts.ScheduleAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.ScheduleRollout>("{\"revision\":-2147483648}")
        );
        Assert.Equal(new[] { "POST /api/v2/rollouts/id/schedule" }, mock.Requests);
    }

    [Fact]
    public async Task ListSubscriptions()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"customer\":{\"id\":\"customer_id_20\",\"name\":\"sample\"},\"notify\":true,\"review\":\"none\",\"segment_reasons\":[\"contract\"],\"status\":\"failed\",\"subscription\":{\"id\":\"subscription_id_49\"}}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Rollouts.ListSubscriptionsAsync("id");
        Assert.Equal(new[] { "GET /api/v2/rollouts/id/subscriptions" }, mock.Requests);
    }

    [Fact]
    public async Task ListSubscriptionPriceChanges()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"currency\":\"sample\",\"effective_date\":\"2024-02-29\",\"lines\":[{\"change\":\"repriced\",\"name\":\"sample\",\"usage\":true}],\"period_months\":2147483647,\"rollout\":\"sample\"}]}"
        );
        await mock.Client.Rollouts.ListSubscriptionPriceChangesAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/subscriptions/id_or_external_id/price-changes" }, mock.Requests);
    }
}

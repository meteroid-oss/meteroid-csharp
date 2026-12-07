// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class SubscriptionsTrialTests
{
    [Fact]
    public async Task PreviewEnd()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"documents\":[{\"currency\":\"sample\",\"lines\":[{\"amount\":-9007199254740993,\"end_date\":\"1999-12-31\",\"id\":\"sample\",\"kind\":\"charge\",\"name\":\"sample\",\"prorated\":false,\"start_date\":\"1999-12-31\",\"tax\":9007199254740993,\"tax_rate\":\"-0.000123\",\"taxable_amount\":9007199254740993,\"total\":9007199254740993}],\"total\":-9007199254740993,\"type\":\"invoice\"}],\"effective_date\":\"2024-02-29\",\"incomplete\":false,\"status\":\"converted\",\"subscription_after\":{\"activation\":\"manual\",\"billing_day_anchor\":123456789,\"cadence\":\"semiannual\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"currency_provisional\":true,\"current_period\":{\"start\":\"1999-12-31\"},\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_63\",\"name\":\"sample\"},\"dates\":{\"start_date\":\"1999-12-31\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_17\"}],\"applied_at\":\"2023-12-31T23:59:59.999-05:30\",\"applied_coupon\":\"applied_coupon_id_7\",\"dates\":{\"end_date\":\"1999-12-31\",\"start_date\":\"1999-12-31\"},\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"id\":\"offer_grant_id_39\",\"source\":{\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_38\"},\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_55\",\"name\":\"sample\"},\"type\":\"retention\"},\"status\":\"ended\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"start\"}}],\"id\":\"subscription_id_19\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":false,\"net_terms\":123456789},\"mrr\":{\"amount\":-9007199254740993,\"currency\":\"sample\"},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_47\"},\"status\":\"trial_active\",\"tax_inclusive\":true,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"add_ons\":[{\"add_on\":{\"code\":\"sample\",\"id\":\"add_on_id_91\"},\"name\":\"sample\",\"quantity\":2147483647}],\"charges\":[{\"product\":\"sample\",\"origin\":\"amendment\"}],\"coupons\":[{\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_56\"},\"redeemed_at\":\"2024-03-15T10:30:45.123+02:00\",\"status\":\"ended\"}],\"entitlement_overrides\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"effect\":\"raise_to\",\"feature\":\"sample\",\"id\":\"entitlement_id_33\",\"level\":\"resource_type\",\"owner\":{\"id\":\"sample\",\"type\":\"plan_version\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"levels\":{\"alpha\":\"12345.6789\"},\"metrics_not_attributed\":[\"sample\"],\"quantities\":{\"alpha\":{\"held\":\"12345.6789\",\"pending\":[{\"effective_at\":\"2023-12-31T23:59:59.999-05:30\",\"value\":\"12345.6789\"}]}},\"schedule\":[{\"effective_date\":\"1999-12-31\",\"id\":\"scheduled_event_id_45\",\"initiated_by_customer\":true,\"type\":\"cancellation\"}],\"warnings\":[\"sample\"]}}"
        );
        await mock.Client.Subscriptions.Trial.PreviewEndAsync("id_or_external_id");
        Assert.Equal(new[] { "POST /api/v2/subscriptions/id_or_external_id/trial/end/preview" }, mock.Requests);
    }

    [Fact]
    public async Task Extend()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_checkout\",\"billing_day_anchor\":123456789,\"cadence\":\"annual\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"currency_provisional\":true,\"current_period\":{\"start\":\"2024-02-29\"},\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_5\",\"name\":\"sample\"},\"dates\":{\"start_date\":\"2024-02-29\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_99\"}],\"applied_at\":\"2024-03-15T10:30:45.123+02:00\",\"applied_coupon\":\"applied_coupon_id_20\",\"dates\":{\"end_date\":\"1999-12-31\",\"start_date\":\"2024-02-29\"},\"discount\":{\"type\":\"percentage\",\"percent\":\"-0.000123\"},\"id\":\"offer_grant_id_1\",\"source\":{\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_63\"},\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_79\",\"name\":\"sample\"},\"type\":\"quote\"},\"status\":\"withdrawn\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"billing_start\"}}],\"id\":\"subscription_id_83\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":-123456789},\"mrr\":{\"amount\":-9007199254740993,\"currency\":\"sample\"},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_71\"},\"status\":\"completed\",\"tax_inclusive\":true,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"add_ons\":[{\"add_on\":{\"code\":\"sample\",\"id\":\"add_on_id_52\"},\"name\":\"sample\",\"quantity\":-2147483648}],\"charges\":[{\"product\":\"sample\",\"origin\":\"plan\"}],\"coupons\":[{\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_12\"},\"redeemed_at\":\"2024-03-15T10:30:45.123+02:00\",\"status\":\"withdrawn\"}],\"entitlement_overrides\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"effect\":\"set\",\"feature\":\"sample\",\"id\":\"entitlement_id_49\",\"level\":\"customer\",\"owner\":{\"id\":\"sample\",\"type\":\"feature\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":{\"type\":\"on\"}}],\"levels\":{\"alpha\":\"12345.6789\"},\"metrics_not_attributed\":[\"sample\"],\"quantities\":{\"alpha\":{\"held\":\"12345.6789\",\"pending\":[{\"effective_at\":\"2024-03-15T10:30:45.123+02:00\",\"value\":\"-0.000123\"}]}},\"schedule\":[{\"effective_date\":\"2024-02-29\",\"id\":\"scheduled_event_id_21\",\"initiated_by_customer\":true,\"type\":\"phase\"}],\"warnings\":[\"sample\"]}"
        );
        await mock.Client.Subscriptions.Trial.ExtendAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.ExtendTrial>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/subscriptions/id_or_external_id/trial/extend" }, mock.Requests);
    }
}

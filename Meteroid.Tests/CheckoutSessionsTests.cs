// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CheckoutSessionsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"add_ons\":[{\"add_on\":{\"code\":\"sample\",\"id\":\"add_on_id_61\"},\"quantity\":-123456789}],\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_60\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"customer\":{\"id\":\"customer_id_67\",\"name\":\"sample\"},\"id\":\"checkout_session_id_39\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":false},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_69\"},\"status\":\"awaiting_payment\",\"type\":\"subscription_activation\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.CheckoutSessions.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/checkout-sessions" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"add_ons\":[{\"add_on\":{\"code\":\"sample\",\"id\":\"add_on_id_53\"},\"quantity\":-2147483648}],\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_24\"}],\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_50\",\"name\":\"sample\"},\"id\":\"checkout_session_id_1\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":true},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_32\"},\"status\":\"completed\",\"type\":\"plan_change\"}"
        );
        await mock.Client.CheckoutSessions.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateCheckoutSession>(
                "{\"customer\":\"sample\",\"plan\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/checkout-sessions" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"add_ons\":[{\"add_on\":{\"code\":\"sample\",\"id\":\"add_on_id_53\"},\"quantity\":-2147483648}],\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_24\"}],\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_50\",\"name\":\"sample\"},\"id\":\"checkout_session_id_1\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":true},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_32\"},\"status\":\"completed\",\"type\":\"plan_change\"}"
        );
        await mock.Client.CheckoutSessions.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/checkout-sessions/id" }, mock.Requests);
    }

    [Fact]
    public async Task Cancel()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"add_ons\":[{\"add_on\":{\"code\":\"sample\",\"id\":\"add_on_id_53\"},\"quantity\":-2147483648}],\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_24\"}],\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_50\",\"name\":\"sample\"},\"id\":\"checkout_session_id_1\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":true},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_32\"},\"status\":\"completed\",\"type\":\"plan_change\"}"
        );
        await mock.Client.CheckoutSessions.CancelAsync("id");
        Assert.Equal(new[] { "POST /api/v2/checkout-sessions/id/cancel" }, mock.Requests);
    }

    [Fact]
    public async Task Complete()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"add_ons\":[{\"add_on\":{\"code\":\"sample\",\"id\":\"add_on_id_53\"},\"quantity\":-2147483648}],\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_24\"}],\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_50\",\"name\":\"sample\"},\"id\":\"checkout_session_id_1\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":true},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_32\"},\"status\":\"completed\",\"type\":\"plan_change\"}"
        );
        await mock.Client.CheckoutSessions.CompleteAsync("id");
        Assert.Equal(new[] { "POST /api/v2/checkout-sessions/id/complete" }, mock.Requests);
    }
}

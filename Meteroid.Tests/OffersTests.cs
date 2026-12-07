// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class OffersTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"archived_at\":\"2023-12-31T23:59:59.999-05:30\",\"catalog\":true,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"description\":\"sample\",\"eligibility\":{\"once_per\":\"plan\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_11\"}],\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"id\":\"offer_grant_id_95\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"start\"}}],\"id\":\"offer_id_47\",\"name\":\"sample\",\"trial\":{\"at_end\":{\"type\":\"convert\"},\"days\":-2147483648,\"entitlements_from\":{\"code\":\"sample\",\"id\":\"plan_id_20\"},\"missing_payment_method\":{\"type\":\"await_payment\"},\"payment_method\":\"optional\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\",\"used_by\":{\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_90\"}],\"plans\":[{\"code\":\"sample\",\"id\":\"plan_id_33\"}],\"subscriptions\":9007199254740993}}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Offers.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/offers" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"catalog\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"description\":\"sample\",\"eligibility\":{\"once_per\":\"product_family\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_62\"}],\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"id\":\"offer_grant_id_57\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"billing_start\"}}],\"id\":\"offer_id_99\",\"name\":\"sample\",\"trial\":{\"at_end\":{\"type\":\"convert\"},\"days\":123456789,\"entitlements_from\":{\"code\":\"sample\",\"id\":\"plan_id_68\"},\"missing_payment_method\":{\"type\":\"await_payment\"},\"payment_method\":\"required\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"used_by\":{\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_33\"}],\"plans\":[{\"code\":\"sample\",\"id\":\"plan_id_5\"}],\"subscriptions\":-9007199254740993}}"
        );
        await mock.Client.Offers.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateOffer>("{\"name\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/offers" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"catalog\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"description\":\"sample\",\"eligibility\":{\"once_per\":\"product_family\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_62\"}],\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"id\":\"offer_grant_id_57\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"billing_start\"}}],\"id\":\"offer_id_99\",\"name\":\"sample\",\"trial\":{\"at_end\":{\"type\":\"convert\"},\"days\":123456789,\"entitlements_from\":{\"code\":\"sample\",\"id\":\"plan_id_68\"},\"missing_payment_method\":{\"type\":\"await_payment\"},\"payment_method\":\"required\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"used_by\":{\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_33\"}],\"plans\":[{\"code\":\"sample\",\"id\":\"plan_id_5\"}],\"subscriptions\":-9007199254740993}}"
        );
        await mock.Client.Offers.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/offers/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"catalog\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"description\":\"sample\",\"eligibility\":{\"once_per\":\"product_family\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_62\"}],\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"id\":\"offer_grant_id_57\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"billing_start\"}}],\"id\":\"offer_id_99\",\"name\":\"sample\",\"trial\":{\"at_end\":{\"type\":\"convert\"},\"days\":123456789,\"entitlements_from\":{\"code\":\"sample\",\"id\":\"plan_id_68\"},\"missing_payment_method\":{\"type\":\"await_payment\"},\"payment_method\":\"required\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"used_by\":{\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_33\"}],\"plans\":[{\"code\":\"sample\",\"id\":\"plan_id_5\"}],\"subscriptions\":-9007199254740993}}"
        );
        await mock.Client.Offers.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateOffer>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/offers/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"catalog\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"description\":\"sample\",\"eligibility\":{\"once_per\":\"product_family\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_62\"}],\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"id\":\"offer_grant_id_57\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"billing_start\"}}],\"id\":\"offer_id_99\",\"name\":\"sample\",\"trial\":{\"at_end\":{\"type\":\"convert\"},\"days\":123456789,\"entitlements_from\":{\"code\":\"sample\",\"id\":\"plan_id_68\"},\"missing_payment_method\":{\"type\":\"await_payment\"},\"payment_method\":\"required\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"used_by\":{\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_33\"}],\"plans\":[{\"code\":\"sample\",\"id\":\"plan_id_5\"}],\"subscriptions\":-9007199254740993}}"
        );
        await mock.Client.Offers.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/offers/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"catalog\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"description\":\"sample\",\"eligibility\":{\"once_per\":\"product_family\"},\"grants\":[{\"type\":\"discount\",\"add_ons\":[{\"code\":\"sample\",\"id\":\"add_on_id_62\"}],\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"id\":\"offer_grant_id_57\",\"window\":{\"duration\":{\"type\":\"forever\"},\"from\":\"billing_start\"}}],\"id\":\"offer_id_99\",\"name\":\"sample\",\"trial\":{\"at_end\":{\"type\":\"convert\"},\"days\":123456789,\"entitlements_from\":{\"code\":\"sample\",\"id\":\"plan_id_68\"},\"missing_payment_method\":{\"type\":\"await_payment\"},\"payment_method\":\"required\"},\"updated_at\":\"2024-03-15T10:30:45.123+02:00\",\"used_by\":{\"coupons\":[{\"code\":\"sample\",\"id\":\"coupon_id_33\"}],\"plans\":[{\"code\":\"sample\",\"id\":\"plan_id_5\"}],\"subscriptions\":-9007199254740993}}"
        );
        await mock.Client.Offers.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/offers/id_or_code/unarchive" }, mock.Requests);
    }
}

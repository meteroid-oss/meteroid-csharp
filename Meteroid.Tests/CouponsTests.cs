// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CouponsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"applies_to\":{},\"archived\":false,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"-0.000123\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_39\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_82\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":true,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Coupons.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/coupons" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"applies_to\":{},\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_1\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_38\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Coupons.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateCoupon>("{\"code\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/coupons" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"applies_to\":{},\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_1\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_38\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Coupons.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/coupons/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"applies_to\":{},\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_1\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_38\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Coupons.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateCoupon>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/coupons/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"applies_to\":{},\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_1\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_38\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Coupons.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/coupons/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Check()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_39\"},\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_5\",\"name\":\"sample\"},\"refusal\":{\"code\":\"already_applied\",\"message\":\"sample\",\"reason\":\"expired\"},\"valid\":true}"
        );
        await mock.Client.Coupons.CheckAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.CheckCoupon>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/coupons/id_or_code/check" }, mock.Requests);
    }

    [Fact]
    public async Task Disable()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"applies_to\":{},\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_1\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_38\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Coupons.DisableAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/coupons/id_or_code/disable" }, mock.Requests);
    }

    [Fact]
    public async Task Enable()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"applies_to\":{},\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_1\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_38\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Coupons.EnableAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/coupons/id_or_code/enable" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"applies_to\":{},\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"disabled\":true,\"discount\":{\"type\":\"percentage\",\"percent\":\"12345.6789\"},\"duration\":{\"type\":\"forever\"},\"id\":\"coupon_id_1\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_38\",\"name\":\"sample\"},\"redemption_count\":-2147483648,\"reusable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Coupons.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/coupons/id_or_code/unarchive" }, mock.Requests);
    }
}

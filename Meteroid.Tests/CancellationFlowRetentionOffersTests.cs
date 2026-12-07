// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CancellationFlowRetentionOffersTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"archived_at\":\"2023-12-31T23:59:59.999-05:30\",\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_41\"},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"description\":\"sample\",\"id\":\"retention_offer_id_0\",\"kind\":\"contact\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_67\",\"name\":\"sample\"},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_12\"},\"title\":\"sample\",\"unavailable\":false,\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}]}"
        );
        await mock.Client.CancellationFlow.RetentionOffers.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/retention-offers" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_19\"},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"description\":\"sample\",\"id\":\"retention_offer_id_90\",\"kind\":\"plan_change\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_50\",\"name\":\"sample\"},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_5\"},\"title\":\"sample\",\"unavailable\":false,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionOffers.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateRetentionOffer>(
                "{\"kind\":\"catalog_offer\",\"title\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/retention-offers" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_19\"},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"description\":\"sample\",\"id\":\"retention_offer_id_90\",\"kind\":\"plan_change\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_50\",\"name\":\"sample\"},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_5\"},\"title\":\"sample\",\"unavailable\":false,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionOffers.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/retention-offers/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_19\"},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"description\":\"sample\",\"id\":\"retention_offer_id_90\",\"kind\":\"plan_change\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_50\",\"name\":\"sample\"},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_5\"},\"title\":\"sample\",\"unavailable\":false,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionOffers.UpdateAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateRetentionOffer>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/retention-offers/id" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"archived_at\":\"2024-03-15T10:30:45.123+02:00\",\"coupon\":{\"code\":\"sample\",\"id\":\"coupon_id_19\"},\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"description\":\"sample\",\"id\":\"retention_offer_id_90\",\"kind\":\"plan_change\",\"offer\":{\"code\":\"sample\",\"id\":\"offer_id_50\",\"name\":\"sample\"},\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_5\"},\"title\":\"sample\",\"unavailable\":false,\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.CancellationFlow.RetentionOffers.ArchiveAsync("id");
        Assert.Equal(new[] { "POST /api/v2/retention-offers/id/archive" }, mock.Requests);
    }
}

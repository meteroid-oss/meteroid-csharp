// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class MetricsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"aggregation\":\"mean\",\"archived\":true,\"attributed_to\":{\"type\":\"customer\"},\"code\":\"sample\",\"counts_money\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"event_code\":\"sample\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_83\"},\"filters\":[{\"op\":\"not_equal\",\"property\":\"sample\",\"values\":[\"sample\"]}],\"id\":\"billable_metric_id_67\",\"name\":\"sample\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Metrics.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/metrics" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"aggregation\":\"max\",\"archived\":false,\"attributed_to\":{\"type\":\"customer\"},\"code\":\"sample\",\"counts_money\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"event_code\":\"sample\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_8\"},\"filters\":[{\"op\":\"not_in\",\"property\":\"sample\",\"values\":[\"sample\"]}],\"id\":\"billable_metric_id_31\",\"name\":\"sample\"}"
        );
        await mock.Client.Metrics.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateMetric>("{\"aggregation\":\"max\",\"name\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/metrics" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"aggregation\":\"max\",\"archived\":false,\"attributed_to\":{\"type\":\"customer\"},\"code\":\"sample\",\"counts_money\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"event_code\":\"sample\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_8\"},\"filters\":[{\"op\":\"not_in\",\"property\":\"sample\",\"values\":[\"sample\"]}],\"id\":\"billable_metric_id_31\",\"name\":\"sample\"}"
        );
        await mock.Client.Metrics.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/metrics/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"aggregation\":\"max\",\"archived\":false,\"attributed_to\":{\"type\":\"customer\"},\"code\":\"sample\",\"counts_money\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"event_code\":\"sample\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_8\"},\"filters\":[{\"op\":\"not_in\",\"property\":\"sample\",\"values\":[\"sample\"]}],\"id\":\"billable_metric_id_31\",\"name\":\"sample\"}"
        );
        await mock.Client.Metrics.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateMetric>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/metrics/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"aggregation\":\"max\",\"archived\":false,\"attributed_to\":{\"type\":\"customer\"},\"code\":\"sample\",\"counts_money\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"event_code\":\"sample\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_8\"},\"filters\":[{\"op\":\"not_in\",\"property\":\"sample\",\"values\":[\"sample\"]}],\"id\":\"billable_metric_id_31\",\"name\":\"sample\"}"
        );
        await mock.Client.Metrics.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/metrics/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task PreviewAttribution()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"additive\":false,\"customer_subscriptions\":\"12345.6789\",\"draft_invoices\":-2147483648,\"from\":\"2024-03-15T10:30:45.123+02:00\",\"not_billed\":\"-0.000123\",\"resource_subscriptions\":\"12345.6789\",\"sampled\":false,\"sampled_customers\":123456789,\"until\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Metrics.PreviewAttributionAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.PreviewAttribution>(
                "{\"attributed_to\":{\"type\":\"customer\"}}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/metrics/id_or_code/attribution/preview" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"aggregation\":\"max\",\"archived\":false,\"attributed_to\":{\"type\":\"customer\"},\"code\":\"sample\",\"counts_money\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"event_code\":\"sample\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_8\"},\"filters\":[{\"op\":\"not_in\",\"property\":\"sample\",\"values\":[\"sample\"]}],\"id\":\"billable_metric_id_31\",\"name\":\"sample\"}"
        );
        await mock.Client.Metrics.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/metrics/id_or_code/unarchive" }, mock.Requests);
    }
}

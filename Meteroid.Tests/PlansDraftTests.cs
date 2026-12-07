// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class PlansDraftTests
{
    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_24\"},\"has_draft\":false,\"id\":\"plan_id_40\",\"listing\":{\"hide_price\":true,\"popular\":true,\"sales_led\":false,\"unlisted\":true},\"name\":\"sample\",\"status\":\"archived\",\"type\":\"standard\"}"
        );
        await mock.Client.Plans.Draft.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.PlanDraft>("{}")
        );
        Assert.Equal(new[] { "PUT /api/v2/plans/id_or_code/draft" }, mock.Requests);
    }

    [Fact]
    public async Task Delete()
    {
        using var mock = new PerseidMock(204, null, "");
        await mock.Client.Plans.Draft.DeleteAsync("id_or_code");
        Assert.Equal(new[] { "DELETE /api/v2/plans/id_or_code/draft" }, mock.Requests);
    }

    [Fact]
    public async Task UpdatePhases()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_24\"},\"has_draft\":false,\"id\":\"plan_id_40\",\"listing\":{\"hide_price\":true,\"popular\":true,\"sales_led\":false,\"unlisted\":true},\"name\":\"sample\",\"status\":\"archived\",\"type\":\"standard\"}"
        );
        await mock.Client.Plans.Draft.UpdatePhasesAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.PlanPhasesInput>("{\"phases\":[{\"offset_months\":123456789}]}")
        );
        Assert.Equal(new[] { "PUT /api/v2/plans/id_or_code/draft/phases" }, mock.Requests);
    }

    [Fact]
    public async Task Publish()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_24\"},\"has_draft\":false,\"id\":\"plan_id_40\",\"listing\":{\"hide_price\":true,\"popular\":true,\"sales_led\":false,\"unlisted\":true},\"name\":\"sample\",\"status\":\"archived\",\"type\":\"standard\"}"
        );
        await mock.Client.Plans.Draft.PublishAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/plans/id_or_code/draft/publish" }, mock.Requests);
    }

    [Fact]
    public async Task UpdateTerm()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_24\"},\"has_draft\":false,\"id\":\"plan_id_40\",\"listing\":{\"hide_price\":true,\"popular\":true,\"sales_led\":false,\"unlisted\":true},\"name\":\"sample\",\"status\":\"archived\",\"type\":\"standard\"}"
        );
        await mock.Client.Plans.Draft.UpdateTermAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.QuoteTerm>("{\"term_months\":-2147483648}")
        );
        Assert.Equal(new[] { "PUT /api/v2/plans/id_or_code/draft/term" }, mock.Requests);
    }

    [Fact]
    public async Task DeleteTerm()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"family\":{\"code\":\"sample\",\"id\":\"product_family_id_24\"},\"has_draft\":false,\"id\":\"plan_id_40\",\"listing\":{\"hide_price\":true,\"popular\":true,\"sales_led\":false,\"unlisted\":true},\"name\":\"sample\",\"status\":\"archived\",\"type\":\"standard\"}"
        );
        await mock.Client.Plans.Draft.DeleteTermAsync("id_or_code");
        Assert.Equal(new[] { "DELETE /api/v2/plans/id_or_code/draft/term" }, mock.Requests);
    }
}

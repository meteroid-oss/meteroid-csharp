// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CreditUnitsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"credit_unit_id_90\",\"name\":\"sample\",\"plural_name\":\"sample\",\"precision\":2147483647,\"prices\":{\"alpha\":\"-0.000123\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.CreditUnits.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/credit-units" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"credit_unit_id_44\",\"name\":\"sample\",\"plural_name\":\"sample\",\"precision\":-123456789,\"prices\":{\"alpha\":\"12345.6789\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.CreditUnits.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateCreditUnit>(
                "{\"code\":\"sample\",\"name\":\"sample\",\"plural_name\":\"sample\",\"precision\":123456789}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/credit-units" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"credit_unit_id_44\",\"name\":\"sample\",\"plural_name\":\"sample\",\"precision\":-123456789,\"prices\":{\"alpha\":\"12345.6789\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.CreditUnits.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/credit-units/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"credit_unit_id_44\",\"name\":\"sample\",\"plural_name\":\"sample\",\"precision\":-123456789,\"prices\":{\"alpha\":\"12345.6789\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.CreditUnits.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateCreditUnit>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/credit-units/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"credit_unit_id_44\",\"name\":\"sample\",\"plural_name\":\"sample\",\"precision\":-123456789,\"prices\":{\"alpha\":\"12345.6789\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.CreditUnits.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/credit-units/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"credit_unit_id_44\",\"name\":\"sample\",\"plural_name\":\"sample\",\"precision\":-123456789,\"prices\":{\"alpha\":\"12345.6789\"},\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.CreditUnits.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/credit-units/id_or_code/unarchive" }, mock.Requests);
    }
}

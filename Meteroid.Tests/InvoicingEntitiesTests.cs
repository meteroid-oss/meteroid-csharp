// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class InvoicingEntitiesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"accounting_currency\":\"sample\",\"address\":{},\"country\":\"country_code_2\",\"default\":true,\"id\":\"invoicing_entity_id_67\",\"legal_name\":\"sample\",\"net_terms\":-123456789}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.InvoicingEntities.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/invoicing-entities" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"accounting_currency\":\"sample\",\"address\":{},\"country\":\"country_code_79\",\"default\":true,\"id\":\"invoicing_entity_id_47\",\"legal_name\":\"sample\",\"net_terms\":123456789}"
        );
        await mock.Client.InvoicingEntities.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/invoicing-entities/id" }, mock.Requests);
    }
}

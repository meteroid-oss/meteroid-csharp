// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CreditsTests
{
    [Fact]
    public async Task ListLedger()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"amount\":-9007199254740993,\"applies_to\":\"usage\",\"balance_after\":9007199254740993,\"effective_at\":\"2023-12-31T23:59:59.999-05:30\",\"grant\":\"credit_grant_id_67\",\"id\":\"ledger_entry_id_39\",\"reason\":\"sample\",\"recorded_at\":\"2023-12-31T23:59:59.999-05:30\",\"sequence\":9007199254740993,\"type\":\"credit\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Credits.ListLedgerAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/credit-ledger" }, mock.Requests);
    }
}

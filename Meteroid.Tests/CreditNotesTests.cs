// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CreditNotesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"credited\":-9007199254740993,\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_40\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_92\",\"name\":\"sample\"},\"debt_cancelled\":9007199254740993,\"files\":{\"pdf\":false,\"xml\":true},\"id\":\"credit_note_id_39\",\"invoice\":{\"id\":\"invoice_id_37\",\"number\":\"sample\"},\"number\":\"sample\",\"origin\":\"plan_change\",\"refunded\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":-9007199254740993,\"tax\":-9007199254740993,\"taxes\":[{\"amount\":-9007199254740993,\"name\":\"sample\",\"rate\":\"-0.000123\",\"taxable_amount\":9007199254740993}],\"total\":-9007199254740993,\"type\":\"debt_cancellation\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.CreditNotes.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/credit-notes" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"credited\":9007199254740993,\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_29\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_2\",\"name\":\"sample\"},\"debt_cancelled\":-9007199254740993,\"files\":{\"pdf\":false,\"xml\":false},\"id\":\"credit_note_id_1\",\"invoice\":{\"id\":\"invoice_id_23\",\"number\":\"sample\"},\"number\":\"sample\",\"origin\":\"cancellation\",\"refunded\":9007199254740993,\"status\":\"finalized\",\"subtotal\":-9007199254740993,\"tax\":9007199254740993,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":-9007199254740993,\"type\":\"debt_cancellation\"}"
        );
        await mock.Client.CreditNotes.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/credit-notes/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"credited\":9007199254740993,\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_29\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_2\",\"name\":\"sample\"},\"debt_cancelled\":-9007199254740993,\"files\":{\"pdf\":false,\"xml\":false},\"id\":\"credit_note_id_1\",\"invoice\":{\"id\":\"invoice_id_23\",\"number\":\"sample\"},\"number\":\"sample\",\"origin\":\"cancellation\",\"refunded\":9007199254740993,\"status\":\"finalized\",\"subtotal\":-9007199254740993,\"tax\":9007199254740993,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":-9007199254740993,\"type\":\"debt_cancellation\"}"
        );
        await mock.Client.CreditNotes.UpdateAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateCreditNote>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/credit-notes/id" }, mock.Requests);
    }

    [Fact]
    public async Task Finalize()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"credited\":9007199254740993,\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_29\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_2\",\"name\":\"sample\"},\"debt_cancelled\":-9007199254740993,\"files\":{\"pdf\":false,\"xml\":false},\"id\":\"credit_note_id_1\",\"invoice\":{\"id\":\"invoice_id_23\",\"number\":\"sample\"},\"number\":\"sample\",\"origin\":\"cancellation\",\"refunded\":9007199254740993,\"status\":\"finalized\",\"subtotal\":-9007199254740993,\"tax\":9007199254740993,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":-9007199254740993,\"type\":\"debt_cancellation\"}"
        );
        await mock.Client.CreditNotes.FinalizeAsync("id");
        Assert.Equal(new[] { "POST /api/v2/credit-notes/id/finalize" }, mock.Requests);
    }

    [Fact]
    public async Task DownloadPdf()
    {
        using var mock = new PerseidMock(200, "application/octet-stream", "sample");
        await using var body = await mock.Client.CreditNotes.DownloadPdfAsync("id");
        Assert.Equal("sample", System.Text.Encoding.UTF8.GetString(await body.ReadAsBytesAsync()));
        Assert.Equal(new[] { "GET /api/v2/credit-notes/id/pdf" }, mock.Requests);
    }

    [Fact]
    public async Task Void()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"credited\":9007199254740993,\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_29\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_2\",\"name\":\"sample\"},\"debt_cancelled\":-9007199254740993,\"files\":{\"pdf\":false,\"xml\":false},\"id\":\"credit_note_id_1\",\"invoice\":{\"id\":\"invoice_id_23\",\"number\":\"sample\"},\"number\":\"sample\",\"origin\":\"cancellation\",\"refunded\":9007199254740993,\"status\":\"finalized\",\"subtotal\":-9007199254740993,\"tax\":9007199254740993,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":-9007199254740993,\"type\":\"debt_cancellation\"}"
        );
        await mock.Client.CreditNotes.VoidAsync("id");
        Assert.Equal(new[] { "POST /api/v2/credit-notes/id/void" }, mock.Requests);
    }

    [Fact]
    public async Task DownloadXml()
    {
        using var mock = new PerseidMock(200, "application/octet-stream", "sample");
        await using var body = await mock.Client.CreditNotes.DownloadXmlAsync("id");
        Assert.Equal("sample", System.Text.Encoding.UTF8.GetString(await body.ReadAsBytesAsync()));
        Assert.Equal(new[] { "GET /api/v2/credit-notes/id/xml" }, mock.Requests);
    }
}

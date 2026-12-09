// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class InvoicesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"amount_due\":-9007199254740993,\"amount_paid\":-9007199254740993,\"applied_credits\":9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_8\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_83\",\"name\":\"sample\"},\"discount\":9007199254740993,\"files\":{\"pdf\":false,\"xml\":false},\"id\":\"invoice_id_67\",\"invoice_date\":\"1999-12-31\",\"net_terms\":2147483647,\"payment_status\":\"paid\",\"period_start\":\"2024-02-29\",\"promotional_credits\":9007199254740993,\"status\":\"uncollectible\",\"subtotal\":9007199254740993,\"tax\":-9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"-0.000123\",\"taxable_amount\":9007199254740993}],\"total\":-9007199254740993,\"type\":\"one_off\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Invoices.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/invoices" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount_due\":-9007199254740993,\"amount_paid\":9007199254740993,\"applied_credits\":-9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_31\",\"name\":\"sample\"},\"discount\":-9007199254740993,\"files\":{\"pdf\":true,\"xml\":true},\"id\":\"invoice_id_81\",\"invoice_date\":\"2024-02-29\",\"net_terms\":123456789,\"payment_status\":\"carried\",\"period_start\":\"1999-12-31\",\"promotional_credits\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":9007199254740993,\"tax\":9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":9007199254740993,\"type\":\"final\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Invoices.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/invoices/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount_due\":-9007199254740993,\"amount_paid\":9007199254740993,\"applied_credits\":-9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_31\",\"name\":\"sample\"},\"discount\":-9007199254740993,\"files\":{\"pdf\":true,\"xml\":true},\"id\":\"invoice_id_81\",\"invoice_date\":\"2024-02-29\",\"net_terms\":123456789,\"payment_status\":\"carried\",\"period_start\":\"1999-12-31\",\"promotional_credits\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":9007199254740993,\"tax\":9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":9007199254740993,\"type\":\"final\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Invoices.UpdateAsync("id", PerseidMock.Decode<global::Meteroid.Models.UpdateInvoice>("{}"));
        Assert.Equal(new[] { "PATCH /api/v2/invoices/id" }, mock.Requests);
    }

    [Fact]
    public async Task Finalize()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount_due\":-9007199254740993,\"amount_paid\":9007199254740993,\"applied_credits\":-9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_31\",\"name\":\"sample\"},\"discount\":-9007199254740993,\"files\":{\"pdf\":true,\"xml\":true},\"id\":\"invoice_id_81\",\"invoice_date\":\"2024-02-29\",\"net_terms\":123456789,\"payment_status\":\"carried\",\"period_start\":\"1999-12-31\",\"promotional_credits\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":9007199254740993,\"tax\":9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":9007199254740993,\"type\":\"final\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Invoices.FinalizeAsync("id");
        Assert.Equal(new[] { "POST /api/v2/invoices/id/finalize" }, mock.Requests);
    }

    [Fact]
    public async Task MarkPaid()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount_due\":-9007199254740993,\"amount_paid\":9007199254740993,\"applied_credits\":-9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_31\",\"name\":\"sample\"},\"discount\":-9007199254740993,\"files\":{\"pdf\":true,\"xml\":true},\"id\":\"invoice_id_81\",\"invoice_date\":\"2024-02-29\",\"net_terms\":123456789,\"payment_status\":\"carried\",\"period_start\":\"1999-12-31\",\"promotional_credits\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":9007199254740993,\"tax\":9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":9007199254740993,\"type\":\"final\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Invoices.MarkPaidAsync("id", PerseidMock.Decode<global::Meteroid.Models.MarkPaid>("{}"));
        Assert.Equal(new[] { "POST /api/v2/invoices/id/mark-paid" }, mock.Requests);
    }

    [Fact]
    public async Task MarkUncollectible()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount_due\":-9007199254740993,\"amount_paid\":9007199254740993,\"applied_credits\":-9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_31\",\"name\":\"sample\"},\"discount\":-9007199254740993,\"files\":{\"pdf\":true,\"xml\":true},\"id\":\"invoice_id_81\",\"invoice_date\":\"2024-02-29\",\"net_terms\":123456789,\"payment_status\":\"carried\",\"period_start\":\"1999-12-31\",\"promotional_credits\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":9007199254740993,\"tax\":9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":9007199254740993,\"type\":\"final\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Invoices.MarkUncollectibleAsync("id");
        Assert.Equal(new[] { "POST /api/v2/invoices/id/mark-uncollectible" }, mock.Requests);
    }

    [Fact]
    public async Task CreatePaymentLink()
    {
        using var mock = new PerseidMock(200, "application/json", "{\"url\":\"sample\"}");
        await mock.Client.Invoices.CreatePaymentLinkAsync("id");
        Assert.Equal(new[] { "POST /api/v2/invoices/id/payment-link" }, mock.Requests);
    }

    [Fact]
    public async Task DownloadPdf()
    {
        using var mock = new PerseidMock(200, "application/octet-stream", "sample");
        await using var body = await mock.Client.Invoices.DownloadPdfAsync("id");
        Assert.Equal("sample", System.Text.Encoding.UTF8.GetString(await body.ReadAsBytesAsync()));
        Assert.Equal(new[] { "GET /api/v2/invoices/id/pdf" }, mock.Requests);
    }

    [Fact]
    public async Task Refresh()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount_due\":-9007199254740993,\"amount_paid\":9007199254740993,\"applied_credits\":-9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_31\",\"name\":\"sample\"},\"discount\":-9007199254740993,\"files\":{\"pdf\":true,\"xml\":true},\"id\":\"invoice_id_81\",\"invoice_date\":\"2024-02-29\",\"net_terms\":123456789,\"payment_status\":\"carried\",\"period_start\":\"1999-12-31\",\"promotional_credits\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":9007199254740993,\"tax\":9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":9007199254740993,\"type\":\"final\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Invoices.RefreshAsync("id");
        Assert.Equal(new[] { "POST /api/v2/invoices/id/refresh" }, mock.Requests);
    }

    [Fact]
    public async Task Void()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"amount_due\":-9007199254740993,\"amount_paid\":9007199254740993,\"applied_credits\":-9007199254740993,\"auto_collection\":true,\"carried_balance\":-9007199254740993,\"coupons\":[{\"amount\":-9007199254740993,\"name\":\"sample\"}],\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_details\":{\"id\":\"customer_id_31\",\"name\":\"sample\"},\"discount\":-9007199254740993,\"files\":{\"pdf\":true,\"xml\":true},\"id\":\"invoice_id_81\",\"invoice_date\":\"2024-02-29\",\"net_terms\":123456789,\"payment_status\":\"carried\",\"period_start\":\"1999-12-31\",\"promotional_credits\":-9007199254740993,\"status\":\"finalized\",\"subtotal\":9007199254740993,\"tax\":9007199254740993,\"tax_inclusive\":true,\"taxes\":[{\"amount\":9007199254740993,\"name\":\"sample\",\"rate\":\"12345.6789\",\"taxable_amount\":9007199254740993}],\"total\":9007199254740993,\"type\":\"final\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Invoices.VoidAsync("id");
        Assert.Equal(new[] { "POST /api/v2/invoices/id/void" }, mock.Requests);
    }

    [Fact]
    public async Task DownloadXml()
    {
        using var mock = new PerseidMock(200, "application/octet-stream", "sample");
        await using var body = await mock.Client.Invoices.DownloadXmlAsync("id");
        Assert.Equal("sample", System.Text.Encoding.UTF8.GetString(await body.ReadAsBytesAsync()));
        Assert.Equal(new[] { "GET /api/v2/invoices/id/xml" }, mock.Requests);
    }
}

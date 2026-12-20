// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CustomersTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"id\":\"customer_id_39\",\"invoicing\":{\"emails\":[\"sample\"],\"entity\":\"invoicing_entity_id_40\",\"preferred_locales\":[\"sample\"]},\"name\":\"sample\",\"tax\":{\"custom_rates\":[{\"name\":\"sample\",\"rate\":\"-0.000123\",\"tax_code\":\"sample\"}],\"status\":\"reverse_charge\"},\"type\":\"individual\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Customers.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/customers" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"id\":\"customer_id_1\",\"invoicing\":{\"emails\":[\"sample\"],\"entity\":\"invoicing_entity_id_44\",\"preferred_locales\":[\"sample\"]},\"name\":\"sample\",\"tax\":{\"custom_rates\":[{\"name\":\"sample\",\"rate\":\"12345.6789\",\"tax_code\":\"sample\"}],\"status\":\"exempt\"},\"type\":\"company\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Customers.CreateAsync(PerseidMock.Decode<global::Meteroid.Models.CreateCustomer>("{}"));
        Assert.Equal(new[] { "POST /api/v2/customers" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"id\":\"customer_id_1\",\"invoicing\":{\"emails\":[\"sample\"],\"entity\":\"invoicing_entity_id_44\",\"preferred_locales\":[\"sample\"]},\"name\":\"sample\",\"tax\":{\"custom_rates\":[{\"name\":\"sample\",\"rate\":\"12345.6789\",\"tax_code\":\"sample\"}],\"status\":\"exempt\"},\"type\":\"company\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Customers.RetrieveAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"id\":\"customer_id_1\",\"invoicing\":{\"emails\":[\"sample\"],\"entity\":\"invoicing_entity_id_44\",\"preferred_locales\":[\"sample\"]},\"name\":\"sample\",\"tax\":{\"custom_rates\":[{\"name\":\"sample\",\"rate\":\"12345.6789\",\"tax_code\":\"sample\"}],\"status\":\"exempt\"},\"type\":\"company\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Customers.UpdateAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.UpdateCustomer>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/customers/id_or_external_id" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"id\":\"customer_id_1\",\"invoicing\":{\"emails\":[\"sample\"],\"entity\":\"invoicing_entity_id_44\",\"preferred_locales\":[\"sample\"]},\"name\":\"sample\",\"tax\":{\"custom_rates\":[{\"name\":\"sample\",\"rate\":\"12345.6789\",\"tax_code\":\"sample\"}],\"status\":\"exempt\"},\"type\":\"company\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Customers.ArchiveAsync("id_or_external_id");
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/archive" }, mock.Requests);
    }

    [Fact]
    public async Task ListPaymentMethodOptions()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"available\":false,\"type\":\"direct_debit\"}]}"
        );
        await mock.Client.Customers.ListPaymentMethodOptionsAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/payment-method-options" }, mock.Requests);
    }

    [Fact]
    public async Task CreatePaymentMethodSetup()
    {
        using var mock = new PerseidMock(200, "application/json", "{\"type\":\"direct_debit\",\"url\":\"sample\"}");
        await mock.Client.Customers.CreatePaymentMethodSetupAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.PaymentMethodSetupInput>(
                "{\"return_url\":\"sample\",\"type\":\"card\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/payment-method-setups" }, mock.Requests);
    }

    [Fact]
    public async Task CreatePortalToken()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"api_url\":\"sample\",\"expires_at\":\"2024-03-15T10:30:45.123+02:00\",\"token\":\"sample\",\"url\":\"sample\"}"
        );
        await mock.Client.Customers.CreatePortalTokenAsync(
            "id_or_external_id",
            PerseidMock.Decode<global::Meteroid.Models.CreatePortalToken>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/portal-token" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"id\":\"customer_id_1\",\"invoicing\":{\"emails\":[\"sample\"],\"entity\":\"invoicing_entity_id_44\",\"preferred_locales\":[\"sample\"]},\"name\":\"sample\",\"tax\":{\"custom_rates\":[{\"name\":\"sample\",\"rate\":\"12345.6789\",\"tax_code\":\"sample\"}],\"status\":\"exempt\"},\"type\":\"company\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Customers.UnarchiveAsync("id_or_external_id");
        Assert.Equal(new[] { "POST /api/v2/customers/id_or_external_id/unarchive" }, mock.Requests);
    }
}

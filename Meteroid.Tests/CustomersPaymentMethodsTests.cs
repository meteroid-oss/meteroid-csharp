// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class CustomersPaymentMethodsTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"default\":true,\"id\":\"customer_payment_method_id_67\",\"label\":\"sample\",\"type\":\"card\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Customers.PaymentMethods.ListAsync("id_or_external_id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/payment-methods" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"default\":true,\"id\":\"customer_payment_method_id_47\",\"label\":\"sample\",\"type\":\"other\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Customers.PaymentMethods.RetrieveAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "GET /api/v2/customers/id_or_external_id/payment-methods/id" }, mock.Requests);
    }

    [Fact]
    public async Task Delete()
    {
        using var mock = new PerseidMock(204, null, "");
        await mock.Client.Customers.PaymentMethods.DeleteAsync("id_or_external_id", "id");
        Assert.Equal(new[] { "DELETE /api/v2/customers/id_or_external_id/payment-methods/id" }, mock.Requests);
    }
}

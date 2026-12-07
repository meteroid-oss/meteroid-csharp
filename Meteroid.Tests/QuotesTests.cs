// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class QuotesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"activation\":\"manual\",\"approval\":\"approved\",\"create_subscription_on_acceptance\":false,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_8\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_3\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":false,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_67\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"pending\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Quotes.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/quotes" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_start\",\"approval\":\"not_required\",\"create_subscription_on_acceptance\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_79\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_57\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"cancelled\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Quotes.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateQuote>("{\"customer\":\"sample\",\"plan\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/quotes" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_start\",\"approval\":\"not_required\",\"create_subscription_on_acceptance\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_79\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_57\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"cancelled\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Quotes.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/quotes/id" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_start\",\"approval\":\"not_required\",\"create_subscription_on_acceptance\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_79\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_57\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"cancelled\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Quotes.UpdateAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.CreateQuote>("{\"customer\":\"sample\",\"plan\":\"sample\"}")
        );
        Assert.Equal(new[] { "PUT /api/v2/quotes/id" }, mock.Requests);
    }

    [Fact]
    public async Task Accept()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_start\",\"approval\":\"not_required\",\"create_subscription_on_acceptance\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_79\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_57\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"cancelled\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Quotes.AcceptAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.AcceptQuote>(
                "{\"email\":\"alice@example.com\",\"name\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/quotes/id/accept" }, mock.Requests);
    }

    [Fact]
    public async Task Cancel()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_start\",\"approval\":\"not_required\",\"create_subscription_on_acceptance\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_79\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_57\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"cancelled\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Quotes.CancelAsync("id", PerseidMock.Decode<global::Meteroid.Models.CancelQuote>("{}"));
        Assert.Equal(new[] { "POST /api/v2/quotes/id/cancel" }, mock.Requests);
    }

    [Fact]
    public async Task Convert()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_start\",\"approval\":\"not_required\",\"create_subscription_on_acceptance\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_79\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_57\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"cancelled\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Quotes.ConvertAsync("id");
        Assert.Equal(new[] { "POST /api/v2/quotes/id/convert" }, mock.Requests);
    }

    [Fact]
    public async Task Duplicate()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"activation\":\"on_start\",\"approval\":\"not_required\",\"create_subscription_on_acceptance\":true,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_88\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_79\",\"invoicing\":{\"auto_finalize\":true,\"charge_automatically\":true,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_57\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"cancelled\",\"updated_at\":\"2024-03-15T10:30:45.123+02:00\"}"
        );
        await mock.Client.Quotes.DuplicateAsync("id", PerseidMock.Decode<global::Meteroid.Models.DuplicateQuote>("{}"));
        Assert.Equal(new[] { "POST /api/v2/quotes/id/duplicate" }, mock.Requests);
    }

    [Fact]
    public async Task Send()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"quote\":{\"activation\":\"manual\",\"approval\":\"approved\",\"create_subscription_on_acceptance\":false,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"currency\":\"sample\",\"custom_properties\":{\"alpha\":{\"key\":\"value\",\"count\":3,\"ratio\":0.5,\"flags\":[true,false],\"nested\":{\"ok\":true}}},\"customer\":{\"id\":\"customer_id_8\",\"name\":\"sample\"},\"customer_actions\":{},\"id\":\"quote_id_3\",\"invoicing\":{\"auto_finalize\":false,\"charge_automatically\":false,\"net_terms\":2147483647},\"number\":\"sample\",\"plan\":{\"code\":\"sample\",\"id\":\"plan_id_67\"},\"sections\":[{\"body\":\"sample\",\"title\":\"sample\"}],\"signers\":{},\"status\":\"pending\",\"updated_at\":\"2023-12-31T23:59:59.999-05:30\"},\"signing_links\":[{\"email\":\"alice@example.com\",\"name\":\"sample\",\"role\":\"countersigner\",\"url\":\"sample\"}]}"
        );
        await mock.Client.Quotes.SendAsync("id", PerseidMock.Decode<global::Meteroid.Models.SendQuote>("{}"));
        Assert.Equal(new[] { "POST /api/v2/quotes/id/send" }, mock.Requests);
    }
}

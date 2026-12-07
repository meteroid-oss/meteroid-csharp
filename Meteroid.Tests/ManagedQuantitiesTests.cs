// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class ManagedQuantitiesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"id\":\"managed_quantity_id_90\",\"name\":\"sample\",\"on_decrease\":\"at_period_end\",\"on_increase\":\"immediately\"}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.ManagedQuantities.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/managed-quantities" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"managed_quantity_id_44\",\"name\":\"sample\",\"on_decrease\":\"at_period_end\",\"on_increase\":\"next_period\"}"
        );
        await mock.Client.ManagedQuantities.CreateAsync(
            PerseidMock.Decode<global::Meteroid.Models.CreateManagedQuantity>(
                "{\"code\":\"sample\",\"name\":\"sample\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/managed-quantities" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"managed_quantity_id_44\",\"name\":\"sample\",\"on_decrease\":\"at_period_end\",\"on_increase\":\"next_period\"}"
        );
        await mock.Client.ManagedQuantities.RetrieveAsync("id_or_code");
        Assert.Equal(new[] { "GET /api/v2/managed-quantities/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Update()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"managed_quantity_id_44\",\"name\":\"sample\",\"on_decrease\":\"at_period_end\",\"on_increase\":\"next_period\"}"
        );
        await mock.Client.ManagedQuantities.UpdateAsync(
            "id_or_code",
            PerseidMock.Decode<global::Meteroid.Models.UpdateManagedQuantity>("{}")
        );
        Assert.Equal(new[] { "PATCH /api/v2/managed-quantities/id_or_code" }, mock.Requests);
    }

    [Fact]
    public async Task Archive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"managed_quantity_id_44\",\"name\":\"sample\",\"on_decrease\":\"at_period_end\",\"on_increase\":\"next_period\"}"
        );
        await mock.Client.ManagedQuantities.ArchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/managed-quantities/id_or_code/archive" }, mock.Requests);
    }

    [Fact]
    public async Task Unarchive()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"archived\":false,\"code\":\"sample\",\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"id\":\"managed_quantity_id_44\",\"name\":\"sample\",\"on_decrease\":\"at_period_end\",\"on_increase\":\"next_period\"}"
        );
        await mock.Client.ManagedQuantities.UnarchiveAsync("id_or_code");
        Assert.Equal(new[] { "POST /api/v2/managed-quantities/id_or_code/unarchive" }, mock.Requests);
    }
}

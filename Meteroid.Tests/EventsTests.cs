// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class EventsTests
{
    [Fact]
    public async Task Ingest()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"accepted\":-9007199254740993,\"rejected\":[{\"event_id\":\"sample\",\"index\":-9007199254740993,\"message\":\"sample\",\"path\":\"sample\"}]}"
        );
        await mock.Client.Events.IngestAsync(
            PerseidMock.Decode<global::Meteroid.Models.IngestEvents>(
                "{\"events\":[{\"code\":\"sample\",\"customer\":\"sample\",\"event_id\":\"sample\"}]}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/events/ingest" }, mock.Requests);
    }

    [Fact]
    public async Task Amend()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"ingested_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Events.AmendAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.AmendEvent>(
                "{\"customer\":\"sample\",\"properties\":{\"alpha\":\"sample\"},\"timestamp\":\"2024-03-15T10:30:45.123+02:00\"}"
            )
        );
        Assert.Equal(new[] { "POST /api/v2/events/id/amend" }, mock.Requests);
    }

    [Fact]
    public async Task Void()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"ingested_at\":\"2023-12-31T23:59:59.999-05:30\"}"
        );
        await mock.Client.Events.VoidAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.VoidEvent>("{\"customer\":\"sample\"}")
        );
        Assert.Equal(new[] { "POST /api/v2/events/id/void" }, mock.Requests);
    }
}

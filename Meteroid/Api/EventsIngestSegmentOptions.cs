// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="EventsApi.IngestSegmentAsync"/>.</summary>
public sealed record EventsIngestSegmentOptions
{
    /// <summary>
    /// Which identity is the customer's alias: <c>group</c> (the default) or <c>user</c>.
    /// </summary>
    public IngestSegmentEventsCustomer? Customer { get; init; }

    /// <summary>
    /// Accept timestamps up to 13 months ago instead of 24 hours.
    /// </summary>
    public bool? AllowBackfilling { get; init; }

    /// <summary>
    /// Makes a retry safe on operations whose <c>x-idempotency</c> is <c>required</c> (<c>400 idempotency_key_required</c> without it) or <c>optional</c>. Kept 24 hours.
    /// - Same key and request: the first response is replayed (<c>Idempotent-Replayed: true</c>), or <c>409 idempotency_response_not_kept</c> if it was not kept (it held a secret, or was larger than 512 KB); read the resource by the problem's <c>id</c>.
    /// - Same key, other request: <c>422 idempotency_key_reused</c>.
    /// - First still running: <c>409 idempotency_request_in_progress</c>.
    /// - First applied, response lost: <c>409 idempotency_response_lost</c>; read the resource.
    /// </summary>
    public string? IdempotencyKey { get; init; }
}

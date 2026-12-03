// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="CreditsApi.CreateCustomerTopUpAsync"/>; the <c>required</c> ones must be set.</summary>
public sealed record CreditsCreateCustomerTopUpOptions
{
    /// <summary>
    /// Required; reuse it only to retry the same request
    /// </summary>
    public required string IdempotencyKey { get; init; }
}

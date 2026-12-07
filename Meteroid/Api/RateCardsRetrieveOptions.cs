// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="RateCardsApi.RetrieveAsync"/>.</summary>
public sealed record RateCardsRetrieveOptions
{
    /// <summary>
    /// The day the rates are read on; today when left out.
    /// </summary>
    public DateOnly? At { get; init; }
}

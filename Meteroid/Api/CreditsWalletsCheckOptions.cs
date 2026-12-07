// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="CreditsWalletsApi.CheckAsync"/>.</summary>
public sealed record CreditsWalletsCheckOptions
{
    /// <summary>
    /// An ISO 4217 currency; the customer's own when neither it nor <c>credit_unit</c> is sent.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Checks the wallet of this credit unit (its code) instead of a currency.
    /// </summary>
    public string? CreditUnit { get; init; }

    /// <summary>
    /// Checks only the credit that can pay for this product (code or id): credit not restricted
    /// to products, and credit restricted to it.
    /// </summary>
    public string? Product { get; init; }

    /// <summary>
    /// Checks only the credit this subscription (id or external id) can spend, net of its own
    /// usage no credit pays: <c>allowed</c> is then the decision the access gate makes for that
    /// subscription's usage.
    /// </summary>
    public string? Subscription { get; init; }
}

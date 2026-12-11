// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A draft could not be issued automatically (<c>invoice.finalize_failed</c>), sent once as it starts
/// failing: it is retried, and issued once what failed it is fixed.
/// </summary>
public sealed partial record InvoiceFinalizeFailedEventData
{
    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// What to fix, fit to show a user.
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error { get; init; }

    /// <summary>The <c>failed_at</c> property.</summary>
    [JsonPropertyName("failed_at")]
    public required DateTimeOffset FailedAt { get; init; }

    /// <summary>The <c>invoice</c> property.</summary>
    [JsonPropertyName("invoice")]
    public required InvoiceRef Invoice { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    public required InvoiceFinalizeFailureReason Reason { get; init; }

    /// <summary>The <c>subscription</c> property.</summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(InvoiceFinalizeFailedEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Error, other.Error)
        && global::Meteroid.Equality.Equal(FailedAt, other.FailedAt)
        && global::Meteroid.Equality.Equal(Invoice, other.Invoice)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Error));
        hash.Add(global::Meteroid.Equality.Hash(FailedAt));
        hash.Add(global::Meteroid.Equality.Hash(Invoice));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// A document a change issues, its amounts in minor units, its lines as an invoice's read.
/// </summary>
public sealed partial record Document
{
    /// <summary>
    /// What is left to pay once the customer's credit applies, in minor units.
    /// </summary>
    [JsonPropertyName("amount_due")]
    public long? AmountDue { get; init; }

    /// <summary>
    /// The coupons it applies; absent when none.
    /// </summary>
    [JsonPropertyName("coupons")]
    public IReadOnlyList<DocumentCoupon>? Coupons { get; init; }

    /// <summary>
    /// ISO 4217.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// What discounts and coupons take off, in minor units.
    /// </summary>
    [JsonPropertyName("discount")]
    public long? Discount { get; init; }

    /// <summary>
    /// Its lines, as an invoice's read.
    /// </summary>
    [JsonPropertyName("lines")]
    public required IReadOnlyList<DocumentLine> Lines { get; init; }

    /// <summary>
    /// The lines' total before discounts, credit and tax, in minor units.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public long? Subtotal { get; init; }

    /// <summary>
    /// The tax, in minor units.
    /// </summary>
    [JsonPropertyName("tax")]
    public long? Tax { get; init; }

    /// <summary>
    /// Its tax by rate; absent when it has none.
    /// </summary>
    [JsonPropertyName("taxes")]
    public IReadOnlyList<DocumentTax>? Taxes { get; init; }

    /// <summary>
    /// The total, tax included, in minor units.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// What the document is.
    /// </summary>
    [JsonPropertyName("type")]
    public required DocumentType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Document? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AmountDue, other.AmountDue)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(Subtotal, other.Subtotal)
        && global::Meteroid.Equality.Equal(Tax, other.Tax)
        && global::Meteroid.Equality.Equal(Taxes, other.Taxes)
        && global::Meteroid.Equality.Equal(Total, other.Total)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AmountDue));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(Subtotal));
        hash.Add(global::Meteroid.Equality.Hash(Tax));
        hash.Add(global::Meteroid.Equality.Hash(Taxes));
        hash.Add(global::Meteroid.Equality.Hash(Total));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// How the subscription it converts to is invoiced.
/// </summary>
public sealed partial record QuoteInvoicingInput
{
    /// <summary>
    /// True when left out.
    /// </summary>
    [JsonPropertyName("auto_finalize")]
    public bool? AutoFinalize { get; init; }

    /// <summary>
    /// True when left out.
    /// </summary>
    [JsonPropertyName("charge_automatically")]
    public bool? ChargeAutomatically { get; init; }

    /// <summary>The <c>memo</c> property.</summary>
    [JsonPropertyName("memo")]
    public string? Memo { get; init; }

    /// <summary>
    /// 0 to 365; the plan's when left out (due on receipt when it sells credit).
    /// </summary>
    [JsonPropertyName("net_terms")]
    public int? NetTerms { get; init; }

    /// <summary>
    /// The customer's purchase order number, printed on its subscription's invoices (advanced
    /// quoting); its signer may also give it when signing.
    /// </summary>
    [JsonPropertyName("purchase_order")]
    public string? PurchaseOrder { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuoteInvoicingInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoFinalize, other.AutoFinalize)
        && global::Meteroid.Equality.Equal(ChargeAutomatically, other.ChargeAutomatically)
        && global::Meteroid.Equality.Equal(Memo, other.Memo)
        && global::Meteroid.Equality.Equal(NetTerms, other.NetTerms)
        && global::Meteroid.Equality.Equal(PurchaseOrder, other.PurchaseOrder)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoFinalize));
        hash.Add(global::Meteroid.Equality.Hash(ChargeAutomatically));
        hash.Add(global::Meteroid.Equality.Hash(Memo));
        hash.Add(global::Meteroid.Equality.Hash(NetTerms));
        hash.Add(global::Meteroid.Equality.Hash(PurchaseOrder));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

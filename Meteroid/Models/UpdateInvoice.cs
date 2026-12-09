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
/// A JSON merge patch of an invoice: its custom properties at any status; its lines, memo,
/// purchase order and due date while it is a draft.
/// </summary>
public sealed partial record UpdateInvoice
{
    /// <summary>
    /// A draft's or an unpaid issued invoice's. <c>false</c>: no automatic charge is made, neither its
    /// first nor a retry; set back to <c>true</c>, its next attempt is planned as the dunning policy
    /// would have.
    /// </summary>
    [JsonPropertyName("auto_collection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<bool?>))]
    public MaybeUnset<bool?> AutoCollection { get; init; }

    /// <summary>
    /// Merged into the invoice's: a key sent <c>null</c> is removed. Validated against the tenant's
    /// invoice custom property definitions.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyDictionary<string, JsonNode>?>))]
    public MaybeUnset<IReadOnlyDictionary<string, JsonNode>?> CustomProperties { get; init; }

    /// <summary>
    /// A draft's; <c>null</c>: its net terms from the day it is issued.
    /// </summary>
    [JsonPropertyName("due_date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DateOnly?>))]
    public MaybeUnset<DateOnly?> DueDate { get; init; }

    /// <summary>
    /// A draft's lines, all of them (a list replaces): a line kept is named by its <c>id</c>, a line
    /// left out is removed, a line without an <c>id</c> is added. The draft then finalizes from these
    /// lines as written, no longer priced again from the usage.
    /// </summary>
    [JsonPropertyName("lines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<InvoiceLineInput>?>))]
    public MaybeUnset<IReadOnlyList<InvoiceLineInput>?> Lines { get; init; }

    /// <summary>
    /// A draft's; <c>null</c> clears it.
    /// </summary>
    [JsonPropertyName("memo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Memo { get; init; }

    /// <summary>
    /// A draft's; <c>null</c> clears it.
    /// </summary>
    [JsonPropertyName("purchase_order")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> PurchaseOrder { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateInvoice? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoCollection, other.AutoCollection)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(DueDate, other.DueDate)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(Memo, other.Memo)
        && global::Meteroid.Equality.Equal(PurchaseOrder, other.PurchaseOrder)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoCollection));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(DueDate));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(Memo));
        hash.Add(global::Meteroid.Equality.Hash(PurchaseOrder));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// A credit note an operator issues against a finalized invoice.
/// </summary>
public sealed partial record IssueCreditNote
{
    /// <summary>
    /// True when it corrects what was billed (days refunded by hand): counted like the notes
    /// Meteroid issues for changes, so no later change gives it back again; it reads
    /// <c>origin: correction</c>. False (by default), a goodwill credit, <c>origin: manual</c>, which caps
    /// what a later change takes back.
    /// </summary>
    [JsonPropertyName("correction")]
    public bool? Correction { get; init; }

    /// <summary>
    /// Validated against the tenant's credit note custom property definitions.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public IReadOnlyDictionary<string, JsonNode>? CustomProperties { get; init; }

    /// <summary>
    /// The invoice credited, by id.
    /// </summary>
    [JsonPropertyName("invoice")]
    public required string Invoice { get; init; }

    /// <summary>
    /// The lines credited; none: every line of the invoice in full.
    /// </summary>
    [JsonPropertyName("lines")]
    public IReadOnlyList<CreditedLine>? Lines { get; init; }

    /// <summary>
    /// A note printed on it.
    /// </summary>
    [JsonPropertyName("memo")]
    public string? Memo { get; init; }

    /// <summary>
    /// Why it is issued.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// With <c>type: refund</c> and <c>status: finalized</c>: the note's <c>refunded</c> amount given back as
    /// it is issued. Without it, no money moves (<c>refund_status: not_started</c>) until it is
    /// refunded from the dashboard.
    /// </summary>
    [JsonPropertyName("refund")]
    public RefundInput? Refund { get; init; }

    /// <summary>
    /// <c>finalized</c> by default.
    /// </summary>
    [JsonPropertyName("status")]
    public IssuedStatus? Status { get; init; }

    /// <summary>
    /// How the credit goes back: to the customer's balance (by default), refunded, or the
    /// invoice's debt cancelled.
    /// </summary>
    [JsonPropertyName("type")]
    public CreditNoteType? Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(IssueCreditNote? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Correction, other.Correction)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Invoice, other.Invoice)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(Memo, other.Memo)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Refund, other.Refund)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Correction));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Invoice));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(Memo));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Refund));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

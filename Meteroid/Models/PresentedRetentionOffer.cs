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
/// What the customer is offered to stay.
/// </summary>
public sealed partial record PresentedRetentionOffer
{
    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>
    /// A coupon offer's discount, e.g. "20% off your next 3 invoices".
    /// </summary>
    [JsonPropertyName("discount_label")]
    public string? DiscountLabel { get; init; }

    /// <summary>
    /// When the discount or the plan change would apply.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public DateOnly? EffectiveDate { get; init; }

    /// <summary>The <c>kind</c> property.</summary>
    [JsonPropertyName("kind")]
    public required RetentionOfferKind Kind { get; init; }

    /// <summary>The <c>next_invoice</c> property.</summary>
    [JsonPropertyName("next_invoice")]
    public NextInvoiceChange? NextInvoice { get; init; }

    /// <summary>
    /// A plan change offer's target plan.
    /// </summary>
    [JsonPropertyName("plan_name")]
    public string? PlanName { get; init; }

    /// <summary>
    /// What else the customer should know, e.g. when the regular price applies again.
    /// </summary>
    [JsonPropertyName("terms")]
    public string? Terms { get; init; }

    /// <summary>The <c>title</c> property.</summary>
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PresentedRetentionOffer? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(DiscountLabel, other.DiscountLabel)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(NextInvoice, other.NextInvoice)
        && global::Meteroid.Equality.Equal(PlanName, other.PlanName)
        && global::Meteroid.Equality.Equal(Terms, other.Terms)
        && global::Meteroid.Equality.Equal(Title, other.Title)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(DiscountLabel));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(NextInvoice));
        hash.Add(global::Meteroid.Equality.Hash(PlanName));
        hash.Add(global::Meteroid.Equality.Hash(Terms));
        hash.Add(global::Meteroid.Equality.Hash(Title));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// A plan of the ladder as its card reads.
/// </summary>
public sealed partial record PricingCard
{
    /// <summary>
    /// With a trial started today: what is billed each period once it ends, the card's base
    /// price; none when the price is not shown or has no base.
    /// </summary>
    [JsonPropertyName("after_trial")]
    public AfterTrial? AfterTrial { get; init; }

    /// <summary>
    /// Where a sales-led card's button leads.
    /// </summary>
    [JsonPropertyName("contact_url")]
    public string? ContactUrl { get; init; }

    /// <summary>
    /// The label of the card's button.
    /// </summary>
    [JsonPropertyName("cta_label")]
    public string? CtaLabel { get; init; }

    /// <summary>
    /// Where a self-serve card's button leads: the product family's sign-up URL or Meteroid's
    /// hosted checkout, with <c>plan</c>, <c>currency</c> and <c>option</c> (when the plan sells the option
    /// shown) as query parameters. For a card with <c>price.levels</c>, append <c>capacity</c>, the
    /// <c>included</c> of the level picked. Append the visitor's <c>utm_*</c> parameters too, so the
    /// purchase is attributed to its campaign. Absent on a sales-led card (see <c>contact_url</c>), or
    /// while the product family has no sign-up URL.
    /// </summary>
    [JsonPropertyName("cta_url")]
    public string? CtaUrl { get; init; }

    /// <summary>
    /// The price as the operator wrote it, to show in place of <c>price</c> (and of "Custom pricing"
    /// when the price is hidden).
    /// </summary>
    [JsonPropertyName("custom_price")]
    public CustomCardPrice? CustomPrice { get; init; }

    /// <summary>
    /// Its price is 0 with no other item: nothing to pay.
    /// </summary>
    [JsonPropertyName("free")]
    public required bool Free { get; init; }

    /// <summary>
    /// The price is not shown: <c>price</c> is none and the card reads "Custom pricing".
    /// </summary>
    [JsonPropertyName("hide_price")]
    public required bool HidePrice { get; init; }

    /// <summary>
    /// The lines listed on the card.
    /// </summary>
    [JsonPropertyName("highlights")]
    public required IReadOnlyList<string> Highlights { get; init; }

    /// <summary>
    /// "Everything in &lt;plan&gt;, plus".
    /// </summary>
    [JsonPropertyName("includes_plan_name")]
    public string? IncludesPlanName { get; init; }

    /// <summary>
    /// The plan's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Under the price when the plan does not sell the option shown ("Billed monthly").
    /// </summary>
    [JsonPropertyName("option_note")]
    public string? OptionNote { get; init; }

    /// <summary>
    /// The aliases of the options the plan sells in the currency.
    /// </summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<string> Options { get; init; }

    /// <summary>
    /// The plan, without version or option.
    /// </summary>
    [JsonPropertyName("plan")]
    public required PlanRef Plan { get; init; }

    /// <summary>
    /// Highlighted.
    /// </summary>
    [JsonPropertyName("popular")]
    public required bool Popular { get; init; }

    /// <summary>
    /// Absent when the plan is not sold in the currency, or its price is hidden.
    /// </summary>
    [JsonPropertyName("price")]
    public CardPrice? Price { get; init; }

    /// <summary>
    /// Sold by contacting sales.
    /// </summary>
    [JsonPropertyName("sales_led")]
    public required bool SalesLed { get; init; }

    /// <summary>
    /// The plan's listing tagline.
    /// </summary>
    [JsonPropertyName("tagline")]
    public string? Tagline { get; init; }

    /// <summary>
    /// The trial's length in days, when the plan has one.
    /// </summary>
    [JsonPropertyName("trial_days")]
    public int? TrialDays { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PricingCard? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AfterTrial, other.AfterTrial)
        && global::Meteroid.Equality.Equal(ContactUrl, other.ContactUrl)
        && global::Meteroid.Equality.Equal(CtaLabel, other.CtaLabel)
        && global::Meteroid.Equality.Equal(CtaUrl, other.CtaUrl)
        && global::Meteroid.Equality.Equal(CustomPrice, other.CustomPrice)
        && global::Meteroid.Equality.Equal(Free, other.Free)
        && global::Meteroid.Equality.Equal(HidePrice, other.HidePrice)
        && global::Meteroid.Equality.Equal(Highlights, other.Highlights)
        && global::Meteroid.Equality.Equal(IncludesPlanName, other.IncludesPlanName)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(OptionNote, other.OptionNote)
        && global::Meteroid.Equality.Equal(Options, other.Options)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Popular, other.Popular)
        && global::Meteroid.Equality.Equal(Price, other.Price)
        && global::Meteroid.Equality.Equal(SalesLed, other.SalesLed)
        && global::Meteroid.Equality.Equal(Tagline, other.Tagline)
        && global::Meteroid.Equality.Equal(TrialDays, other.TrialDays)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AfterTrial));
        hash.Add(global::Meteroid.Equality.Hash(ContactUrl));
        hash.Add(global::Meteroid.Equality.Hash(CtaLabel));
        hash.Add(global::Meteroid.Equality.Hash(CtaUrl));
        hash.Add(global::Meteroid.Equality.Hash(CustomPrice));
        hash.Add(global::Meteroid.Equality.Hash(Free));
        hash.Add(global::Meteroid.Equality.Hash(HidePrice));
        hash.Add(global::Meteroid.Equality.Hash(Highlights));
        hash.Add(global::Meteroid.Equality.Hash(IncludesPlanName));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(OptionNote));
        hash.Add(global::Meteroid.Equality.Hash(Options));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Popular));
        hash.Add(global::Meteroid.Equality.Hash(Price));
        hash.Add(global::Meteroid.Equality.Hash(SalesLed));
        hash.Add(global::Meteroid.Equality.Hash(Tagline));
        hash.Add(global::Meteroid.Equality.Hash(TrialDays));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

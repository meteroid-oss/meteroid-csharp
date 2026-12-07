// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a quote's charge comes from: <c>plan</c> its plan's (its price the plan's, overridden or
/// discounted); <c>add_on</c> an add-on's; <c>added</c> added to this quote beside its plan.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<QuoteChargeOrigin>))]
public readonly partial record struct QuoteChargeOrigin(string Value) : IStringEnum<QuoteChargeOrigin>
{
    /// <summary><c>plan</c></summary>
    public static QuoteChargeOrigin Plan { get; } = new("plan");

    /// <summary><c>add_on</c></summary>
    public static QuoteChargeOrigin AddOn { get; } = new("add_on");

    /// <summary><c>added</c></summary>
    public static QuoteChargeOrigin Added { get; } = new("added");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "plan" or "add_on" or "added";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>add_on</c></summary>
        public const string AddOn = "add_on";

        /// <summary><c>added</c></summary>
        public const string Added = "added";
    }

    static QuoteChargeOrigin IStringEnum<QuoteChargeOrigin>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator QuoteChargeOrigin(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a grant's window counts from: <c>start</c> the subscription's start, its trial's first day
/// when it has one; <c>billing_start</c> when billing starts, a free trial's end.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OfferGrantFrom>))]
public readonly partial record struct OfferGrantFrom(string Value) : IStringEnum<OfferGrantFrom>
{
    /// <summary><c>start</c></summary>
    public static OfferGrantFrom Start { get; } = new("start");

    /// <summary><c>billing_start</c></summary>
    public static OfferGrantFrom BillingStart { get; } = new("billing_start");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "start" or "billing_start";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>start</c></summary>
        public const string Start = "start";

        /// <summary><c>billing_start</c></summary>
        public const string BillingStart = "billing_start";
    }

    static OfferGrantFrom IStringEnum<OfferGrantFrom>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OfferGrantFrom(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

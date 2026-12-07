// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// <c>paid</c> credit was bought and applies after tax, like a payment; <c>promotional</c> credit was given
/// and applies before tax, like a discount.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<GrantType>))]
public readonly partial record struct GrantType(string Value) : IStringEnum<GrantType>
{
    /// <summary><c>paid</c></summary>
    public static GrantType Paid { get; } = new("paid");

    /// <summary><c>promotional</c></summary>
    public static GrantType Promotional { get; } = new("promotional");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "paid" or "promotional";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>paid</c></summary>
        public const string Paid = "paid";

        /// <summary><c>promotional</c></summary>
        public const string Promotional = "promotional";
    }

    static GrantType IStringEnum<GrantType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator GrantType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

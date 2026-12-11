// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a metric's usage is: a quantity, or an amount of money in the subscription's currency.
/// The portal and pricing pages show money as amounts; a percentage or a price from events bills
/// the sum as an amount either way.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<MetricMeasure>))]
public readonly partial record struct MetricMeasure(string Value) : IStringEnum<MetricMeasure>
{
    /// <summary><c>quantity</c></summary>
    public static MetricMeasure Quantity { get; } = new("quantity");

    /// <summary><c>money</c></summary>
    public static MetricMeasure Money { get; } = new("money");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "quantity" or "money";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>quantity</c></summary>
        public const string Quantity = "quantity";

        /// <summary><c>money</c></summary>
        public const string Money = "money";
    }

    static MetricMeasure IStringEnum<MetricMeasure>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator MetricMeasure(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

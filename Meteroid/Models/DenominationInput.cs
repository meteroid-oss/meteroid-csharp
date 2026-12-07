// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a card's rates are in: <c>money</c> (the default), a rate per currency on each key;
/// <c>credit_unit</c>, rates in the card's <c>credit_unit</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DenominationInput>))]
public readonly partial record struct DenominationInput(string Value) : IStringEnum<DenominationInput>
{
    /// <summary><c>money</c></summary>
    public static DenominationInput Money { get; } = new("money");

    /// <summary><c>credit_unit</c></summary>
    public static DenominationInput CreditUnit { get; } = new("credit_unit");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "money" or "credit_unit";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>money</c></summary>
        public const string Money = "money";

        /// <summary><c>credit_unit</c></summary>
        public const string CreditUnit = "credit_unit";
    }

    static DenominationInput IStringEnum<DenominationInput>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DenominationInput(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a customer sets up: a card, or a direct debit mandate on their bank account.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PaymentMethodSetupType>))]
public readonly partial record struct PaymentMethodSetupType(string Value) : IStringEnum<PaymentMethodSetupType>
{
    /// <summary><c>card</c></summary>
    public static PaymentMethodSetupType Card { get; } = new("card");

    /// <summary><c>direct_debit</c></summary>
    public static PaymentMethodSetupType DirectDebit { get; } = new("direct_debit");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "card" or "direct_debit";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>card</c></summary>
        public const string Card = "card";

        /// <summary><c>direct_debit</c></summary>
        public const string DirectDebit = "direct_debit";
    }

    static PaymentMethodSetupType IStringEnum<PaymentMethodSetupType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PaymentMethodSetupType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

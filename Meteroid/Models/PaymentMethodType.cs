// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a payment method is.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PaymentMethodType>))]
public readonly partial record struct PaymentMethodType(string Value) : IStringEnum<PaymentMethodType>
{
    /// <summary><c>card</c></summary>
    public static PaymentMethodType Card { get; } = new("card");

    /// <summary><c>transfer</c></summary>
    public static PaymentMethodType Transfer { get; } = new("transfer");

    /// <summary><c>direct_debit_sepa</c></summary>
    public static PaymentMethodType DirectDebitSepa { get; } = new("direct_debit_sepa");

    /// <summary><c>direct_debit_ach</c></summary>
    public static PaymentMethodType DirectDebitAch { get; } = new("direct_debit_ach");

    /// <summary><c>direct_debit_bacs</c></summary>
    public static PaymentMethodType DirectDebitBacs { get; } = new("direct_debit_bacs");

    /// <summary><c>other</c></summary>
    public static PaymentMethodType Other { get; } = new("other");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value is "card" or "transfer" or "direct_debit_sepa" or "direct_debit_ach" or "direct_debit_bacs" or "other";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>card</c></summary>
        public const string Card = "card";

        /// <summary><c>transfer</c></summary>
        public const string Transfer = "transfer";

        /// <summary><c>direct_debit_sepa</c></summary>
        public const string DirectDebitSepa = "direct_debit_sepa";

        /// <summary><c>direct_debit_ach</c></summary>
        public const string DirectDebitAch = "direct_debit_ach";

        /// <summary><c>direct_debit_bacs</c></summary>
        public const string DirectDebitBacs = "direct_debit_bacs";

        /// <summary><c>other</c></summary>
        public const string Other = "other";
    }

    static PaymentMethodType IStringEnum<PaymentMethodType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PaymentMethodType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the credit came from. <c>purchase</c> covers top-ups and paid credit packs; <c>adjustment</c> is
/// returned by a negative or voided invoice; <c>migrated</c> is the balance from before credit
/// grants; <c>overpayment</c> is money collected above an invoice's amount.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<GrantSource>))]
public readonly partial record struct GrantSource(string Value) : IStringEnum<GrantSource>
{
    /// <summary><c>manual</c></summary>
    public static GrantSource Manual { get; } = new("manual");

    /// <summary><c>purchase</c></summary>
    public static GrantSource Purchase { get; } = new("purchase");

    /// <summary><c>plan</c></summary>
    public static GrantSource Plan { get; } = new("plan");

    /// <summary><c>credit_note</c></summary>
    public static GrantSource CreditNote { get; } = new("credit_note");

    /// <summary><c>adjustment</c></summary>
    public static GrantSource Adjustment { get; } = new("adjustment");

    /// <summary><c>migrated</c></summary>
    public static GrantSource Migrated { get; } = new("migrated");

    /// <summary><c>rollover</c></summary>
    public static GrantSource Rollover { get; } = new("rollover");

    /// <summary><c>coupon</c></summary>
    public static GrantSource Coupon { get; } = new("coupon");

    /// <summary><c>overpayment</c></summary>
    public static GrantSource Overpayment { get; } = new("overpayment");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "manual"
                or "purchase"
                or "plan"
                or "credit_note"
                or "adjustment"
                or "migrated"
                or "rollover"
                or "coupon"
                or "overpayment";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>manual</c></summary>
        public const string Manual = "manual";

        /// <summary><c>purchase</c></summary>
        public const string Purchase = "purchase";

        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>credit_note</c></summary>
        public const string CreditNote = "credit_note";

        /// <summary><c>adjustment</c></summary>
        public const string Adjustment = "adjustment";

        /// <summary><c>migrated</c></summary>
        public const string Migrated = "migrated";

        /// <summary><c>rollover</c></summary>
        public const string Rollover = "rollover";

        /// <summary><c>coupon</c></summary>
        public const string Coupon = "coupon";

        /// <summary><c>overpayment</c></summary>
        public const string Overpayment = "overpayment";
    }

    static GrantSource IStringEnum<GrantSource>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator GrantSource(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

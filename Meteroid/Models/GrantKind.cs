// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The group a grant is shown in: <c>included</c> (credit a plan includes, renewed with it),
/// <c>prepaid</c> (credit bought), <c>bonus</c> (credit given) or <c>account_balance</c> (the customer's money
/// that pays any invoice: credit notes, returned invoices, the balance from before grants).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<GrantKind>))]
public readonly partial record struct GrantKind(string Value) : IStringEnum<GrantKind>
{
    /// <summary><c>included</c></summary>
    public static GrantKind Included { get; } = new("included");

    /// <summary><c>prepaid</c></summary>
    public static GrantKind Prepaid { get; } = new("prepaid");

    /// <summary><c>bonus</c></summary>
    public static GrantKind Bonus { get; } = new("bonus");

    /// <summary><c>account_balance</c></summary>
    public static GrantKind AccountBalance { get; } = new("account_balance");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "included" or "prepaid" or "bonus" or "account_balance";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>included</c></summary>
        public const string Included = "included";

        /// <summary><c>prepaid</c></summary>
        public const string Prepaid = "prepaid";

        /// <summary><c>bonus</c></summary>
        public const string Bonus = "bonus";

        /// <summary><c>account_balance</c></summary>
        public const string AccountBalance = "account_balance";
    }

    static GrantKind IStringEnum<GrantKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator GrantKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

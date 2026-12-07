// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What usage priced in a credit unit does once the customer's credit in it runs out, in the
/// words of a feature's <c>at_limit</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AtZero>))]
public readonly partial record struct AtZero(string Value) : IStringEnum<AtZero>
{
    /// <summary><c>deny_new</c></summary>
    public static AtZero DenyNew { get; } = new("deny_new");

    /// <summary><c>allow_and_bill</c></summary>
    public static AtZero AllowAndBill { get; } = new("allow_and_bill");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "deny_new" or "allow_and_bill";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>deny_new</c></summary>
        public const string DenyNew = "deny_new";

        /// <summary><c>allow_and_bill</c></summary>
        public const string AllowAndBill = "allow_and_bill";
    }

    static AtZero IStringEnum<AtZero>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AtZero(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

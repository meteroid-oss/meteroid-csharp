// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What reaching a limit does. <c>deny</c>: a check past the limit plus <c>grace_percent</c> answers refused,
/// advice your app enforces: usage it still sends is ingested and billed. <c>allow_and_bill</c>: never
/// refused, and bills nothing itself: only a price on the metric does, from its own included units.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AtLimit>))]
public readonly partial record struct AtLimit(string Value) : IStringEnum<AtLimit>
{
    /// <summary><c>deny</c></summary>
    public static AtLimit Deny { get; } = new("deny");

    /// <summary><c>allow_and_bill</c></summary>
    public static AtLimit AllowAndBill { get; } = new("allow_and_bill");

    /// <summary><c>deny_new</c></summary>
    public static AtLimit DenyNew { get; } = new("deny_new");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "deny" or "allow_and_bill" or "deny_new";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>deny</c></summary>
        public const string Deny = "deny";

        /// <summary><c>allow_and_bill</c></summary>
        public const string AllowAndBill = "allow_and_bill";

        /// <summary><c>deny_new</c></summary>
        public const string DenyNew = "deny_new";
    }

    static AtLimit IStringEnum<AtLimit>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AtLimit(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

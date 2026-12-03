// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// <c>DENY</c>: a check past the limit plus <c>grace_pct</c> answers refused, advice your app enforces: usage
/// it still sends is ingested and billed. <c>ALLOW_AND_BILL</c>: never refused, and bills nothing itself:
/// only a price on the metric does, from its own included units. <c>DENY_NEW</c>: limits your app counts.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PolicyAtLimit>))]
public readonly partial record struct PolicyAtLimit(string Value) : IStringEnum<PolicyAtLimit>
{
    /// <summary><c>DENY</c></summary>
    public static PolicyAtLimit Deny { get; } = new("DENY");

    /// <summary><c>ALLOW_AND_BILL</c></summary>
    public static PolicyAtLimit AllowAndBill { get; } = new("ALLOW_AND_BILL");

    /// <summary><c>DENY_NEW</c></summary>
    public static PolicyAtLimit DenyNew { get; } = new("DENY_NEW");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "DENY" or "ALLOW_AND_BILL" or "DENY_NEW";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>DENY</c></summary>
        public const string Deny = "DENY";

        /// <summary><c>ALLOW_AND_BILL</c></summary>
        public const string AllowAndBill = "ALLOW_AND_BILL";

        /// <summary><c>DENY_NEW</c></summary>
        public const string DenyNew = "DENY_NEW";
    }

    static PolicyAtLimit IStringEnum<PolicyAtLimit>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PolicyAtLimit(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

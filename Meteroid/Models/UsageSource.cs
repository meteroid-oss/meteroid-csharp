// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the usage came from: <c>read</c> when checking, or <c>live</c>: kept up to date as usage events
/// arrive (a plan feature). A credit balance read is the balance as invoiced, before the usage
/// not invoiced yet; a live one takes that usage out.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<UsageSource>))]
public readonly partial record struct UsageSource(string Value) : IStringEnum<UsageSource>
{
    /// <summary><c>read</c></summary>
    public static UsageSource Read { get; } = new("read");

    /// <summary><c>live</c></summary>
    public static UsageSource Live { get; } = new("live");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "read" or "live";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>read</c></summary>
        public const string Read = "read";

        /// <summary><c>live</c></summary>
        public const string Live = "live";
    }

    static UsageSource IStringEnum<UsageSource>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator UsageSource(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

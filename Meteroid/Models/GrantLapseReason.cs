// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a grant's credit lapsed.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<GrantLapseReason>))]
public readonly partial record struct GrantLapseReason(string Value) : IStringEnum<GrantLapseReason>
{
    /// <summary><c>expired</c></summary>
    public static GrantLapseReason Expired { get; } = new("expired");

    /// <summary><c>subscription_ended</c></summary>
    public static GrantLapseReason SubscriptionEnded { get; } = new("subscription_ended");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "expired" or "subscription_ended";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>expired</c></summary>
        public const string Expired = "expired";

        /// <summary><c>subscription_ended</c></summary>
        public const string SubscriptionEnded = "subscription_ended";
    }

    static GrantLapseReason IStringEnum<GrantLapseReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator GrantLapseReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EntitlementCheckReasonType>))]
public readonly partial record struct EntitlementCheckReasonType(string Value) : IStringEnum<EntitlementCheckReasonType>
{
    /// <summary><c>denied</c></summary>
    public static EntitlementCheckReasonType Denied { get; } = new("denied");

    /// <summary><c>misconfigured</c></summary>
    public static EntitlementCheckReasonType Misconfigured { get; } = new("misconfigured");

    /// <summary><c>unavailable</c></summary>
    public static EntitlementCheckReasonType Unavailable { get; } = new("unavailable");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "denied" or "misconfigured" or "unavailable";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>denied</c></summary>
        public const string Denied = "denied";

        /// <summary><c>misconfigured</c></summary>
        public const string Misconfigured = "misconfigured";

        /// <summary><c>unavailable</c></summary>
        public const string Unavailable = "unavailable";
    }

    static EntitlementCheckReasonType IStringEnum<EntitlementCheckReasonType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EntitlementCheckReasonType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

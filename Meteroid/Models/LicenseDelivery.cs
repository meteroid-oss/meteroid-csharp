// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a license reaches its installation: <c>online</c>, activated once with a one-time code then
/// refreshed by the installation; <c>offline</c>, signed at once for an air-gapped installation, never
/// refreshed; <c>ephemeral</c>, a reusable code for CI and other short-lived installations, each
/// activation getting a license of <c>ephemeral_hours</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LicenseDelivery>))]
public readonly partial record struct LicenseDelivery(string Value) : IStringEnum<LicenseDelivery>
{
    /// <summary><c>online</c></summary>
    public static LicenseDelivery Online { get; } = new("online");

    /// <summary><c>offline</c></summary>
    public static LicenseDelivery Offline { get; } = new("offline");

    /// <summary><c>ephemeral</c></summary>
    public static LicenseDelivery Ephemeral { get; } = new("ephemeral");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "online" or "offline" or "ephemeral";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>online</c></summary>
        public const string Online = "online";

        /// <summary><c>offline</c></summary>
        public const string Offline = "offline";

        /// <summary><c>ephemeral</c></summary>
        public const string Ephemeral = "ephemeral";
    }

    static LicenseDelivery IStringEnum<LicenseDelivery>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LicenseDelivery(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RenewalMode>))]
public readonly partial record struct RenewalMode(string Value) : IStringEnum<RenewalMode>
{
    /// <summary><c>RENEWING</c></summary>
    public static RenewalMode Renewing { get; } = new("RENEWING");

    /// <summary><c>ENDING</c></summary>
    public static RenewalMode Ending { get; } = new("ENDING");

    /// <summary><c>CANCELLING</c></summary>
    public static RenewalMode Cancelling { get; } = new("CANCELLING");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "RENEWING" or "ENDING" or "CANCELLING";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>RENEWING</c></summary>
        public const string Renewing = "RENEWING";

        /// <summary><c>ENDING</c></summary>
        public const string Ending = "ENDING";

        /// <summary><c>CANCELLING</c></summary>
        public const string Cancelling = "CANCELLING";
    }

    static RenewalMode IStringEnum<RenewalMode>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RenewalMode(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

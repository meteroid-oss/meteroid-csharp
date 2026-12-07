// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What the date of a renewal notice is.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RenewalMode>))]
public readonly partial record struct RenewalMode(string Value) : IStringEnum<RenewalMode>
{
    /// <summary><c>renewing</c></summary>
    public static RenewalMode Renewing { get; } = new("renewing");

    /// <summary><c>ending</c></summary>
    public static RenewalMode Ending { get; } = new("ending");

    /// <summary><c>cancelling</c></summary>
    public static RenewalMode Cancelling { get; } = new("cancelling");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "renewing" or "ending" or "cancelling";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>renewing</c></summary>
        public const string Renewing = "renewing";

        /// <summary><c>ending</c></summary>
        public const string Ending = "ending";

        /// <summary><c>cancelling</c></summary>
        public const string Cancelling = "cancelling";
    }

    static RenewalMode IStringEnum<RenewalMode>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RenewalMode(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

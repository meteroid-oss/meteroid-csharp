// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The software serving the API.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Edition>))]
public readonly partial record struct Edition(string Value) : IStringEnum<Edition>
{
    /// <summary><c>oss</c></summary>
    public static Edition Oss { get; } = new("oss");

    /// <summary><c>enterprise</c></summary>
    public static Edition Enterprise { get; } = new("enterprise");

    /// <summary><c>cloud</c></summary>
    public static Edition Cloud { get; } = new("cloud");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "oss" or "enterprise" or "cloud";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>oss</c></summary>
        public const string Oss = "oss";

        /// <summary><c>enterprise</c></summary>
        public const string Enterprise = "enterprise";

        /// <summary><c>cloud</c></summary>
        public const string Cloud = "cloud";
    }

    static Edition IStringEnum<Edition>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Edition(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

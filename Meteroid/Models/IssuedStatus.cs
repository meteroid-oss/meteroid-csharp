// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The status a credit note is issued in.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<IssuedStatus>))]
public readonly partial record struct IssuedStatus(string Value) : IStringEnum<IssuedStatus>
{
    /// <summary><c>finalized</c></summary>
    public static IssuedStatus Finalized { get; } = new("finalized");

    /// <summary><c>draft</c></summary>
    public static IssuedStatus Draft { get; } = new("draft");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "finalized" or "draft";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>finalized</c></summary>
        public const string Finalized = "finalized";

        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";
    }

    static IssuedStatus IStringEnum<IssuedStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator IssuedStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

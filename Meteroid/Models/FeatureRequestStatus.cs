// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureRequestStatus>))]
public readonly partial record struct FeatureRequestStatus(string Value) : IStringEnum<FeatureRequestStatus>
{
    /// <summary><c>open</c></summary>
    public static FeatureRequestStatus Open { get; } = new("open");

    /// <summary><c>accepted</c></summary>
    public static FeatureRequestStatus Accepted { get; } = new("accepted");

    /// <summary><c>declined</c></summary>
    public static FeatureRequestStatus Declined { get; } = new("declined");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "open" or "accepted" or "declined";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>open</c></summary>
        public const string Open = "open";

        /// <summary><c>accepted</c></summary>
        public const string Accepted = "accepted";

        /// <summary><c>declined</c></summary>
        public const string Declined = "declined";
    }

    static FeatureRequestStatus IStringEnum<FeatureRequestStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureRequestStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

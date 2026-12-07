// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<GetPlanVersion>))]
public readonly partial record struct GetPlanVersion(string Value) : IStringEnum<GetPlanVersion>
{
    /// <summary><c>active</c></summary>
    public static GetPlanVersion Active { get; } = new("active");

    /// <summary><c>draft</c></summary>
    public static GetPlanVersion Draft { get; } = new("draft");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "active" or "draft";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";
    }

    static GetPlanVersion IStringEnum<GetPlanVersion>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator GetPlanVersion(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

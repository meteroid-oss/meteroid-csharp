// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a feature is: <c>active</c>, entitling as its rows say; <c>disabled</c>, entitling no one, its
/// rows kept; <c>archived</c>, hidden with its rows until unarchived, its code free for another
/// feature.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureStatus>))]
public readonly partial record struct FeatureStatus(string Value) : IStringEnum<FeatureStatus>
{
    /// <summary><c>active</c></summary>
    public static FeatureStatus Active { get; } = new("active");

    /// <summary><c>disabled</c></summary>
    public static FeatureStatus Disabled { get; } = new("disabled");

    /// <summary><c>archived</c></summary>
    public static FeatureStatus Archived { get; } = new("archived");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "active" or "disabled" or "archived";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>disabled</c></summary>
        public const string Disabled = "disabled";

        /// <summary><c>archived</c></summary>
        public const string Archived = "archived";
    }

    static FeatureStatus IStringEnum<FeatureStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

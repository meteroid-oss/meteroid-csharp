// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a version is in its life: <c>draft</c>, being written and not sold yet; <c>active</c>, the one
/// new subscriptions get; <c>superseded</c>, published then replaced by a later version, its
/// subscriptions keeping it.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<VersionStatus>))]
public readonly partial record struct VersionStatus(string Value) : IStringEnum<VersionStatus>
{
    /// <summary><c>draft</c></summary>
    public static VersionStatus Draft { get; } = new("draft");

    /// <summary><c>active</c></summary>
    public static VersionStatus Active { get; } = new("active");

    /// <summary><c>superseded</c></summary>
    public static VersionStatus Superseded { get; } = new("superseded");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "draft" or "active" or "superseded";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";

        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>superseded</c></summary>
        public const string Superseded = "superseded";
    }

    static VersionStatus IStringEnum<VersionStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator VersionStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What the credit pays: <c>all</c>, any charge (the default), or <c>usage</c> charges only.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AppliesTo>))]
public readonly partial record struct AppliesTo(string Value) : IStringEnum<AppliesTo>
{
    /// <summary><c>all</c></summary>
    public static AppliesTo All { get; } = new("all");

    /// <summary><c>usage</c></summary>
    public static AppliesTo Usage { get; } = new("usage");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "all" or "usage";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>all</c></summary>
        public const string All = "all";

        /// <summary><c>usage</c></summary>
        public const string Usage = "usage";
    }

    static AppliesTo IStringEnum<AppliesTo>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AppliesTo(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

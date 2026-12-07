// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a value applies: for the customer as a whole (across all its resources), or for each
/// resource of <c>resource_type</c> (per site).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LevelKind>))]
public readonly partial record struct LevelKind(string Value) : IStringEnum<LevelKind>
{
    /// <summary><c>customer</c></summary>
    public static LevelKind Customer { get; } = new("customer");

    /// <summary><c>resource_type</c></summary>
    public static LevelKind ResourceType { get; } = new("resource_type");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "customer" or "resource_type";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>resource_type</c></summary>
        public const string ResourceType = "resource_type";
    }

    static LevelKind IStringEnum<LevelKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LevelKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

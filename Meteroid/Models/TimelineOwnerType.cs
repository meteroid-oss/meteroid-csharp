// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a timeline entry is of.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TimelineOwnerType>))]
public readonly partial record struct TimelineOwnerType(string Value) : IStringEnum<TimelineOwnerType>
{
    /// <summary><c>phase</c></summary>
    public static TimelineOwnerType Phase { get; } = new("phase");

    /// <summary><c>item</c></summary>
    public static TimelineOwnerType Item { get; } = new("item");

    /// <summary><c>renewal</c></summary>
    public static TimelineOwnerType Renewal { get; } = new("renewal");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "phase" or "item" or "renewal";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>phase</c></summary>
        public const string Phase = "phase";

        /// <summary><c>item</c></summary>
        public const string Item = "item";

        /// <summary><c>renewal</c></summary>
        public const string Renewal = "renewal";
    }

    static TimelineOwnerType IStringEnum<TimelineOwnerType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TimelineOwnerType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

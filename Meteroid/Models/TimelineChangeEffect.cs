// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a change does to an entry of the timeline.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TimelineChangeEffect>))]
public readonly partial record struct TimelineChangeEffect(string Value) : IStringEnum<TimelineChangeEffect>
{
    /// <summary><c>kept</c></summary>
    public static TimelineChangeEffect Kept { get; } = new("kept");

    /// <summary><c>inactive</c></summary>
    public static TimelineChangeEffect Inactive { get; } = new("inactive");

    /// <summary><c>prorated</c></summary>
    public static TimelineChangeEffect Prorated { get; } = new("prorated");

    /// <summary><c>dropped</c></summary>
    public static TimelineChangeEffect Dropped { get; } = new("dropped");

    /// <summary><c>switch_replaced</c></summary>
    public static TimelineChangeEffect SwitchReplaced { get; } = new("switch_replaced");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "kept" or "inactive" or "prorated" or "dropped" or "switch_replaced";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>kept</c></summary>
        public const string Kept = "kept";

        /// <summary><c>inactive</c></summary>
        public const string Inactive = "inactive";

        /// <summary><c>prorated</c></summary>
        public const string Prorated = "prorated";

        /// <summary><c>dropped</c></summary>
        public const string Dropped = "dropped";

        /// <summary><c>switch_replaced</c></summary>
        public const string SwitchReplaced = "switch_replaced";
    }

    static TimelineChangeEffect IStringEnum<TimelineChangeEffect>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TimelineChangeEffect(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

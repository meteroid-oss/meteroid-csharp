// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a period's events are aggregated into its usage: <c>count</c> counts them; <c>sum</c>, <c>mean</c>,
/// <c>min</c> and <c>max</c> read the numeric <c>aggregation_key</c> property; <c>latest</c> takes the value of the
/// last event; <c>count_distinct</c> counts the distinct values of <c>aggregation_key</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Aggregation>))]
public readonly partial record struct Aggregation(string Value) : IStringEnum<Aggregation>
{
    /// <summary><c>count</c></summary>
    public static Aggregation Count { get; } = new("count");

    /// <summary><c>latest</c></summary>
    public static Aggregation Latest { get; } = new("latest");

    /// <summary><c>max</c></summary>
    public static Aggregation Max { get; } = new("max");

    /// <summary><c>min</c></summary>
    public static Aggregation Min { get; } = new("min");

    /// <summary><c>mean</c></summary>
    public static Aggregation Mean { get; } = new("mean");

    /// <summary><c>sum</c></summary>
    public static Aggregation Sum { get; } = new("sum");

    /// <summary><c>count_distinct</c></summary>
    public static Aggregation CountDistinct { get; } = new("count_distinct");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "count" or "latest" or "max" or "min" or "mean" or "sum" or "count_distinct";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>count</c></summary>
        public const string Count = "count";

        /// <summary><c>latest</c></summary>
        public const string Latest = "latest";

        /// <summary><c>max</c></summary>
        public const string Max = "max";

        /// <summary><c>min</c></summary>
        public const string Min = "min";

        /// <summary><c>mean</c></summary>
        public const string Mean = "mean";

        /// <summary><c>sum</c></summary>
        public const string Sum = "sum";

        /// <summary><c>count_distinct</c></summary>
        public const string CountDistinct = "count_distinct";
    }

    static Aggregation IStringEnum<Aggregation>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Aggregation(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

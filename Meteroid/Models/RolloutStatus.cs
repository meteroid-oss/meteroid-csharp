// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutStatus>))]
public readonly partial record struct RolloutStatus(string Value) : IStringEnum<RolloutStatus>
{
    /// <summary><c>draft</c></summary>
    public static RolloutStatus Draft { get; } = new("draft");

    /// <summary><c>scheduled</c></summary>
    public static RolloutStatus Scheduled { get; } = new("scheduled");

    /// <summary><c>completed</c></summary>
    public static RolloutStatus Completed { get; } = new("completed");

    /// <summary><c>cancelled</c></summary>
    public static RolloutStatus Cancelled { get; } = new("cancelled");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "draft" or "scheduled" or "completed" or "cancelled";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";

        /// <summary><c>scheduled</c></summary>
        public const string Scheduled = "scheduled";

        /// <summary><c>completed</c></summary>
        public const string Completed = "completed";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";
    }

    static RolloutStatus IStringEnum<RolloutStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

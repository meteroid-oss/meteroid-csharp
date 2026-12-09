// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the retries of an invoice's failed automatic charge stand.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DunningStatus>))]
public readonly partial record struct DunningStatus(string Value) : IStringEnum<DunningStatus>
{
    /// <summary><c>retrying</c></summary>
    public static DunningStatus Retrying { get; } = new("retrying");

    /// <summary><c>stopped</c></summary>
    public static DunningStatus Stopped { get; } = new("stopped");

    /// <summary><c>exhausted</c></summary>
    public static DunningStatus Exhausted { get; } = new("exhausted");

    /// <summary><c>paused</c></summary>
    public static DunningStatus Paused { get; } = new("paused");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "retrying" or "stopped" or "exhausted" or "paused";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>retrying</c></summary>
        public const string Retrying = "retrying";

        /// <summary><c>stopped</c></summary>
        public const string Stopped = "stopped";

        /// <summary><c>exhausted</c></summary>
        public const string Exhausted = "exhausted";

        /// <summary><c>paused</c></summary>
        public const string Paused = "paused";
    }

    static DunningStatus IStringEnum<DunningStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DunningStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

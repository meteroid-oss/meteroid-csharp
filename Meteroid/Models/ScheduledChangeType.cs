// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a scheduled change does: <c>plan_change</c> moves the subscription to another plan, option
/// or version; <c>cancellation</c> ends it; <c>amendment</c> adds or removes charges and add-ons.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ScheduledChangeType>))]
public readonly partial record struct ScheduledChangeType(string Value) : IStringEnum<ScheduledChangeType>
{
    /// <summary><c>plan_change</c></summary>
    public static ScheduledChangeType PlanChange { get; } = new("plan_change");

    /// <summary><c>cancellation</c></summary>
    public static ScheduledChangeType Cancellation { get; } = new("cancellation");

    /// <summary><c>amendment</c></summary>
    public static ScheduledChangeType Amendment { get; } = new("amendment");

    /// <summary><c>phase</c></summary>
    public static ScheduledChangeType Phase { get; } = new("phase");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "plan_change" or "cancellation" or "amendment" or "phase";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>plan_change</c></summary>
        public const string PlanChange = "plan_change";

        /// <summary><c>cancellation</c></summary>
        public const string Cancellation = "cancellation";

        /// <summary><c>amendment</c></summary>
        public const string Amendment = "amendment";

        /// <summary><c>phase</c></summary>
        public const string Phase = "phase";
    }

    static ScheduledChangeType IStringEnum<ScheduledChangeType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ScheduledChangeType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a subscription of a rollout stands: <c>preparing</c> its proposal, <c>ready</c> to be written,
/// <c>left_out</c> or <c>blocked</c> with why, <c>written</c> on it, <c>applied</c>, <c>changed</c> since scheduled,
/// <c>withdrawn</c>, <c>superseded</c>, or <c>failed</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutSubscriptionStatus>))]
public readonly partial record struct RolloutSubscriptionStatus(string Value) : IStringEnum<RolloutSubscriptionStatus>
{
    /// <summary><c>preparing</c></summary>
    public static RolloutSubscriptionStatus Preparing { get; } = new("preparing");

    /// <summary><c>ready</c></summary>
    public static RolloutSubscriptionStatus Ready { get; } = new("ready");

    /// <summary><c>left_out</c></summary>
    public static RolloutSubscriptionStatus LeftOut { get; } = new("left_out");

    /// <summary><c>blocked</c></summary>
    public static RolloutSubscriptionStatus Blocked { get; } = new("blocked");

    /// <summary><c>written</c></summary>
    public static RolloutSubscriptionStatus Written { get; } = new("written");

    /// <summary><c>applied</c></summary>
    public static RolloutSubscriptionStatus Applied { get; } = new("applied");

    /// <summary><c>changed</c></summary>
    public static RolloutSubscriptionStatus Changed { get; } = new("changed");

    /// <summary><c>withdrawn</c></summary>
    public static RolloutSubscriptionStatus Withdrawn { get; } = new("withdrawn");

    /// <summary><c>superseded</c></summary>
    public static RolloutSubscriptionStatus Superseded { get; } = new("superseded");

    /// <summary><c>failed</c></summary>
    public static RolloutSubscriptionStatus Failed { get; } = new("failed");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "preparing"
                or "ready"
                or "left_out"
                or "blocked"
                or "written"
                or "applied"
                or "changed"
                or "withdrawn"
                or "superseded"
                or "failed";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>preparing</c></summary>
        public const string Preparing = "preparing";

        /// <summary><c>ready</c></summary>
        public const string Ready = "ready";

        /// <summary><c>left_out</c></summary>
        public const string LeftOut = "left_out";

        /// <summary><c>blocked</c></summary>
        public const string Blocked = "blocked";

        /// <summary><c>written</c></summary>
        public const string Written = "written";

        /// <summary><c>applied</c></summary>
        public const string Applied = "applied";

        /// <summary><c>changed</c></summary>
        public const string Changed = "changed";

        /// <summary><c>withdrawn</c></summary>
        public const string Withdrawn = "withdrawn";

        /// <summary><c>superseded</c></summary>
        public const string Superseded = "superseded";

        /// <summary><c>failed</c></summary>
        public const string Failed = "failed";
    }

    static RolloutSubscriptionStatus IStringEnum<RolloutSubscriptionStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutSubscriptionStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

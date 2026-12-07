// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// When it moves: <c>at_renewal</c>, <c>term_end</c> (a contract, by its renewal), <c>ramp</c> (half of each
/// price change on a renewal, all of it on the next), <c>delayed</c> (over the shock line), <c>pay_less</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutTrack>))]
public readonly partial record struct RolloutTrack(string Value) : IStringEnum<RolloutTrack>
{
    /// <summary><c>at_renewal</c></summary>
    public static RolloutTrack AtRenewal { get; } = new("at_renewal");

    /// <summary><c>term_end</c></summary>
    public static RolloutTrack TermEnd { get; } = new("term_end");

    /// <summary><c>ramp</c></summary>
    public static RolloutTrack Ramp { get; } = new("ramp");

    /// <summary><c>delayed</c></summary>
    public static RolloutTrack Delayed { get; } = new("delayed");

    /// <summary><c>pay_less</c></summary>
    public static RolloutTrack PayLess { get; } = new("pay_less");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "at_renewal" or "term_end" or "ramp" or "delayed" or "pay_less";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>at_renewal</c></summary>
        public const string AtRenewal = "at_renewal";

        /// <summary><c>term_end</c></summary>
        public const string TermEnd = "term_end";

        /// <summary><c>ramp</c></summary>
        public const string Ramp = "ramp";

        /// <summary><c>delayed</c></summary>
        public const string Delayed = "delayed";

        /// <summary><c>pay_less</c></summary>
        public const string PayLess = "pay_less";
    }

    static RolloutTrack IStringEnum<RolloutTrack>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutTrack(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

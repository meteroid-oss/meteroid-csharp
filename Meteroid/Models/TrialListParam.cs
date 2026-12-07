// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The trials a list narrows to.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TrialListParam>))]
public readonly partial record struct TrialListParam(string Value) : IStringEnum<TrialListParam>
{
    /// <summary><c>ending</c></summary>
    public static TrialListParam Ending { get; } = new("ending");

    /// <summary><c>awaiting_decision</c></summary>
    public static TrialListParam AwaitingDecision { get; } = new("awaiting_decision");

    /// <summary><c>awaiting_payment</c></summary>
    public static TrialListParam AwaitingPayment { get; } = new("awaiting_payment");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "ending" or "awaiting_decision" or "awaiting_payment";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>ending</c></summary>
        public const string Ending = "ending";

        /// <summary><c>awaiting_decision</c></summary>
        public const string AwaitingDecision = "awaiting_decision";

        /// <summary><c>awaiting_payment</c></summary>
        public const string AwaitingPayment = "awaiting_payment";
    }

    static TrialListParam IStringEnum<TrialListParam>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TrialListParam(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

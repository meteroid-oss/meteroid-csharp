// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What an owner's silence decides at the review deadline: <c>keep</c> where it is, or <c>accept</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutReviewDefault>))]
public readonly partial record struct RolloutReviewDefault(string Value) : IStringEnum<RolloutReviewDefault>
{
    /// <summary><c>keep</c></summary>
    public static RolloutReviewDefault Keep { get; } = new("keep");

    /// <summary><c>accept</c></summary>
    public static RolloutReviewDefault Accept { get; } = new("accept");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "keep" or "accept";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>keep</c></summary>
        public const string Keep = "keep";

        /// <summary><c>accept</c></summary>
        public const string Accept = "accept";
    }

    static RolloutReviewDefault IStringEnum<RolloutReviewDefault>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutReviewDefault(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

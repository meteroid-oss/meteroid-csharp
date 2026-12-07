// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A sales-led subscription's review by its owner: <c>pending</c>, <c>accepted</c>, <c>adjusted</c> (its prices
/// or date), <c>kept</c> where it is; <c>none</c> when it needs none.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutReview>))]
public readonly partial record struct RolloutReview(string Value) : IStringEnum<RolloutReview>
{
    /// <summary><c>none</c></summary>
    public static RolloutReview None { get; } = new("none");

    /// <summary><c>pending</c></summary>
    public static RolloutReview Pending { get; } = new("pending");

    /// <summary><c>accepted</c></summary>
    public static RolloutReview Accepted { get; } = new("accepted");

    /// <summary><c>adjusted</c></summary>
    public static RolloutReview Adjusted { get; } = new("adjusted");

    /// <summary><c>kept</c></summary>
    public static RolloutReview Kept { get; } = new("kept");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "none" or "pending" or "accepted" or "adjusted" or "kept";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>none</c></summary>
        public const string None = "none";

        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>accepted</c></summary>
        public const string Accepted = "accepted";

        /// <summary><c>adjusted</c></summary>
        public const string Adjusted = "adjusted";

        /// <summary><c>kept</c></summary>
        public const string Kept = "kept";
    }

    static RolloutReview IStringEnum<RolloutReview>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutReview(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

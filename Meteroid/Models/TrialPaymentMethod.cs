// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Whether sign-up, checkout and the pricing page ask for a payment method to start the trial:
/// <c>required</c> or <c>optional</c>. A subscription's activation decides for itself.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TrialPaymentMethod>))]
public readonly partial record struct TrialPaymentMethod(string Value) : IStringEnum<TrialPaymentMethod>
{
    /// <summary><c>required</c></summary>
    public static TrialPaymentMethod Required { get; } = new("required");

    /// <summary><c>optional</c></summary>
    public static TrialPaymentMethod Optional { get; } = new("optional");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "required" or "optional";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>required</c></summary>
        public const string Required = "required";

        /// <summary><c>optional</c></summary>
        public const string Optional = "optional";
    }

    static TrialPaymentMethod IStringEnum<TrialPaymentMethod>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TrialPaymentMethod(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

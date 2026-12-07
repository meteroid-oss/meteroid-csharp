// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a contract bills once: <c>termination_fee</c> ending its term early, <c>milestone</c> a milestone
/// of its payment schedule.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ContractChargeType>))]
public readonly partial record struct ContractChargeType(string Value) : IStringEnum<ContractChargeType>
{
    /// <summary><c>termination_fee</c></summary>
    public static ContractChargeType TerminationFee { get; } = new("termination_fee");

    /// <summary><c>milestone</c></summary>
    public static ContractChargeType Milestone { get; } = new("milestone");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "termination_fee" or "milestone";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>termination_fee</c></summary>
        public const string TerminationFee = "termination_fee";

        /// <summary><c>milestone</c></summary>
        public const string Milestone = "milestone";
    }

    static ContractChargeType IStringEnum<ContractChargeType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ContractChargeType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

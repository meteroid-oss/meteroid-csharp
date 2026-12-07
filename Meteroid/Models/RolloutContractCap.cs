// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a contract's increase is capped by: <c>contract_uplift</c> (its term's own, none without
/// one) or <c>rollout_cap</c> (<c>cap_percent</c>).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutContractCap>))]
public readonly partial record struct RolloutContractCap(string Value) : IStringEnum<RolloutContractCap>
{
    /// <summary><c>contract_uplift</c></summary>
    public static RolloutContractCap ContractUplift { get; } = new("contract_uplift");

    /// <summary><c>rollout_cap</c></summary>
    public static RolloutContractCap RolloutCap { get; } = new("rollout_cap");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "contract_uplift" or "rollout_cap";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>contract_uplift</c></summary>
        public const string ContractUplift = "contract_uplift";

        /// <summary><c>rollout_cap</c></summary>
        public const string RolloutCap = "rollout_cap";
    }

    static RolloutContractCap IStringEnum<RolloutContractCap>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutContractCap(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

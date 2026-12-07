// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a level's value was made: each row's part, the subscriptions that could decide it, the
/// counts your app reported, and a limit counted from credits' balance.
/// </summary>
public sealed partial record LevelExplain
{
    /// <summary>The <c>app_counts</c> property.</summary>
    [JsonPropertyName("app_counts")]
    public required IReadOnlyList<AppCountExplain> AppCounts { get; init; }

    /// <summary>The <c>candidates</c> property.</summary>
    [JsonPropertyName("candidates")]
    public required IReadOnlyList<DecidingCandidate> Candidates { get; init; }

    /// <summary>The <c>contributions</c> property.</summary>
    [JsonPropertyName("contributions")]
    public required IReadOnlyList<Contribution> Contributions { get; init; }

    /// <summary>The <c>credit_balance</c> property.</summary>
    [JsonPropertyName("credit_balance")]
    public CreditBalanceExplain? CreditBalance { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(LevelExplain? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppCounts, other.AppCounts)
        && global::Meteroid.Equality.Equal(Candidates, other.Candidates)
        && global::Meteroid.Equality.Equal(Contributions, other.Contributions)
        && global::Meteroid.Equality.Equal(CreditBalance, other.CreditBalance)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppCounts));
        hash.Add(global::Meteroid.Equality.Hash(Candidates));
        hash.Add(global::Meteroid.Equality.Hash(Contributions));
        hash.Add(global::Meteroid.Equality.Hash(CreditBalance));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

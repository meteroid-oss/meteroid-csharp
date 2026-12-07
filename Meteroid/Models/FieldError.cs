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
/// A field the request was refused for.
/// </summary>
public sealed partial record FieldError
{
    /// <summary>
    /// Why the field is refused.
    /// </summary>
    [JsonPropertyName("code")]
    public required FieldErrorCode Code { get; init; }

    /// <summary>
    /// What is wrong with it, in English, for a person to read; it may change at any time.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>
    /// JSON pointer into the request body (<c>/charges/0/prices/1/model</c>), or the parameter or
    /// header name (<c>limit</c>, <c>Idempotency-Key</c>).
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(FieldError? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Message, other.Message)
        && global::Meteroid.Equality.Equal(Path, other.Path)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Message));
        hash.Add(global::Meteroid.Equality.Hash(Path));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

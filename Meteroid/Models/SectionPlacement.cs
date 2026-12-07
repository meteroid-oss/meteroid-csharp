// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a section reads on the document: <c>before_pricing</c> or <c>after_pricing</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SectionPlacement>))]
public readonly partial record struct SectionPlacement(string Value) : IStringEnum<SectionPlacement>
{
    /// <summary><c>before_pricing</c></summary>
    public static SectionPlacement BeforePricing { get; } = new("before_pricing");

    /// <summary><c>after_pricing</c></summary>
    public static SectionPlacement AfterPricing { get; } = new("after_pricing");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "before_pricing" or "after_pricing";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>before_pricing</c></summary>
        public const string BeforePricing = "before_pricing";

        /// <summary><c>after_pricing</c></summary>
        public const string AfterPricing = "after_pricing";
    }

    static SectionPlacement IStringEnum<SectionPlacement>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SectionPlacement(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

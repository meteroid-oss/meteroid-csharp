// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<IngestSegmentEventsCustomer>))]
public readonly partial record struct IngestSegmentEventsCustomer(string Value)
    : IStringEnum<IngestSegmentEventsCustomer>
{
    /// <summary><c>group</c></summary>
    public static IngestSegmentEventsCustomer Group { get; } = new("group");

    /// <summary><c>user</c></summary>
    public static IngestSegmentEventsCustomer User { get; } = new("user");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "group" or "user";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>group</c></summary>
        public const string Group = "group";

        /// <summary><c>user</c></summary>
        public const string User = "user";
    }

    static IngestSegmentEventsCustomer IStringEnum<IngestSegmentEventsCustomer>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator IngestSegmentEventsCustomer(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why the check, or a level, refuses. When several apply, the first in this list is given.
/// New reasons may be added: treat an unknown one as a refusal.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CheckReason>))]
public readonly partial record struct CheckReason(string Value) : IStringEnum<CheckReason>
{
    /// <summary><c>resource_required</c></summary>
    public static CheckReason ResourceRequired { get; } = new("resource_required");

    /// <summary><c>metric_not_found</c></summary>
    public static CheckReason MetricNotFound { get; } = new("metric_not_found");

    /// <summary><c>not_subscribed</c></summary>
    public static CheckReason NotSubscribed { get; } = new("not_subscribed");

    /// <summary><c>not_entitled</c></summary>
    public static CheckReason NotEntitled { get; } = new("not_entitled");

    /// <summary><c>usage_unavailable</c></summary>
    public static CheckReason UsageUnavailable { get; } = new("usage_unavailable");

    /// <summary><c>limit_reached</c></summary>
    public static CheckReason LimitReached { get; } = new("limit_reached");

    /// <summary><c>credit_exhausted</c></summary>
    public static CheckReason CreditExhausted { get; } = new("credit_exhausted");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "resource_required"
                or "metric_not_found"
                or "not_subscribed"
                or "not_entitled"
                or "usage_unavailable"
                or "limit_reached"
                or "credit_exhausted";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>resource_required</c></summary>
        public const string ResourceRequired = "resource_required";

        /// <summary><c>metric_not_found</c></summary>
        public const string MetricNotFound = "metric_not_found";

        /// <summary><c>not_subscribed</c></summary>
        public const string NotSubscribed = "not_subscribed";

        /// <summary><c>not_entitled</c></summary>
        public const string NotEntitled = "not_entitled";

        /// <summary><c>usage_unavailable</c></summary>
        public const string UsageUnavailable = "usage_unavailable";

        /// <summary><c>limit_reached</c></summary>
        public const string LimitReached = "limit_reached";

        /// <summary><c>credit_exhausted</c></summary>
        public const string CreditExhausted = "credit_exhausted";
    }

    static CheckReason IStringEnum<CheckReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CheckReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

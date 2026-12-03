// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public readonly partial record struct ErrorCode(string Value) : IStringEnum<ErrorCode>
{
    /// <summary><c>BAD_REQUEST</c></summary>
    public static ErrorCode BadRequest { get; } = new("BAD_REQUEST");

    /// <summary><c>NOT_FOUND</c></summary>
    public static ErrorCode NotFound { get; } = new("NOT_FOUND");

    /// <summary><c>CONFLICT</c></summary>
    public static ErrorCode Conflict { get; } = new("CONFLICT");

    /// <summary><c>FORBIDDEN</c></summary>
    public static ErrorCode Forbidden { get; } = new("FORBIDDEN");

    /// <summary><c>UNAUTHORIZED</c></summary>
    public static ErrorCode Unauthorized { get; } = new("UNAUTHORIZED");

    /// <summary><c>TOKEN_EXPIRED</c></summary>
    public static ErrorCode TokenExpired { get; } = new("TOKEN_EXPIRED");

    /// <summary><c>TOO_MANY_REQUESTS</c></summary>
    public static ErrorCode TooManyRequests { get; } = new("TOO_MANY_REQUESTS");

    /// <summary><c>INTERNAL_SERVER_ERROR</c></summary>
    public static ErrorCode InternalServerError { get; } = new("INTERNAL_SERVER_ERROR");

    /// <summary><c>RESOURCE_REQUIRED</c></summary>
    public static ErrorCode ResourceRequired { get; } = new("RESOURCE_REQUIRED");

    /// <summary><c>NOT_SUBSCRIBED</c></summary>
    public static ErrorCode NotSubscribed { get; } = new("NOT_SUBSCRIBED");

    /// <summary><c>RESOURCE_TYPE_ARCHIVED</c></summary>
    public static ErrorCode ResourceTypeArchived { get; } = new("RESOURCE_TYPE_ARCHIVED");

    /// <summary><c>RESOURCE_LIMIT_REACHED</c></summary>
    public static ErrorCode ResourceLimitReached { get; } = new("RESOURCE_LIMIT_REACHED");

    /// <summary><c>RESOURCE_HIERARCHY_UNSUPPORTED</c></summary>
    public static ErrorCode ResourceHierarchyUnsupported { get; } = new("RESOURCE_HIERARCHY_UNSUPPORTED");

    /// <summary><c>IDEMPOTENCY_KEY_REUSED</c></summary>
    public static ErrorCode IdempotencyKeyReused { get; } = new("IDEMPOTENCY_KEY_REUSED");

    /// <summary><c>STALE_SET</c></summary>
    public static ErrorCode StaleSet { get; } = new("STALE_SET");

    /// <summary><c>RESOURCE_KEY_CLASH</c></summary>
    public static ErrorCode ResourceKeyClash { get; } = new("RESOURCE_KEY_CLASH");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "BAD_REQUEST"
                or "NOT_FOUND"
                or "CONFLICT"
                or "FORBIDDEN"
                or "UNAUTHORIZED"
                or "TOKEN_EXPIRED"
                or "TOO_MANY_REQUESTS"
                or "INTERNAL_SERVER_ERROR"
                or "RESOURCE_REQUIRED"
                or "NOT_SUBSCRIBED"
                or "RESOURCE_TYPE_ARCHIVED"
                or "RESOURCE_LIMIT_REACHED"
                or "RESOURCE_HIERARCHY_UNSUPPORTED"
                or "IDEMPOTENCY_KEY_REUSED"
                or "STALE_SET"
                or "RESOURCE_KEY_CLASH";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>BAD_REQUEST</c></summary>
        public const string BadRequest = "BAD_REQUEST";

        /// <summary><c>NOT_FOUND</c></summary>
        public const string NotFound = "NOT_FOUND";

        /// <summary><c>CONFLICT</c></summary>
        public const string Conflict = "CONFLICT";

        /// <summary><c>FORBIDDEN</c></summary>
        public const string Forbidden = "FORBIDDEN";

        /// <summary><c>UNAUTHORIZED</c></summary>
        public const string Unauthorized = "UNAUTHORIZED";

        /// <summary><c>TOKEN_EXPIRED</c></summary>
        public const string TokenExpired = "TOKEN_EXPIRED";

        /// <summary><c>TOO_MANY_REQUESTS</c></summary>
        public const string TooManyRequests = "TOO_MANY_REQUESTS";

        /// <summary><c>INTERNAL_SERVER_ERROR</c></summary>
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";

        /// <summary><c>RESOURCE_REQUIRED</c></summary>
        public const string ResourceRequired = "RESOURCE_REQUIRED";

        /// <summary><c>NOT_SUBSCRIBED</c></summary>
        public const string NotSubscribed = "NOT_SUBSCRIBED";

        /// <summary><c>RESOURCE_TYPE_ARCHIVED</c></summary>
        public const string ResourceTypeArchived = "RESOURCE_TYPE_ARCHIVED";

        /// <summary><c>RESOURCE_LIMIT_REACHED</c></summary>
        public const string ResourceLimitReached = "RESOURCE_LIMIT_REACHED";

        /// <summary><c>RESOURCE_HIERARCHY_UNSUPPORTED</c></summary>
        public const string ResourceHierarchyUnsupported = "RESOURCE_HIERARCHY_UNSUPPORTED";

        /// <summary><c>IDEMPOTENCY_KEY_REUSED</c></summary>
        public const string IdempotencyKeyReused = "IDEMPOTENCY_KEY_REUSED";

        /// <summary><c>STALE_SET</c></summary>
        public const string StaleSet = "STALE_SET";

        /// <summary><c>RESOURCE_KEY_CLASH</c></summary>
        public const string ResourceKeyClash = "RESOURCE_KEY_CLASH";
    }

    static ErrorCode IStringEnum<ErrorCode>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ErrorCode(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

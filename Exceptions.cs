using System;

namespace ShopSavvy.DataApi
{
    /// <summary>
    /// Base exception for ShopSavvy API errors
    /// </summary>
    public class ShopSavvyApiException : Exception
    {
        public ShopSavvyApiException(string message) : base(message) { }
        public ShopSavvyApiException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Machine-readable error code from the API's error_detail, for example
        /// "ERR_RATE_LIMIT". Null when the server did not send one (older responses).
        /// </summary>
        public string? Code { get; internal set; }

        /// <summary>One-line fix suggested by the API (error_detail.action), or null.</summary>
        public string? Action { get; internal set; }

        /// <summary>Documentation link for this error code (error_detail.docs_url), or null.</summary>
        public string? DocsUrl { get; internal set; }

        /// <summary>Request id (meta.request_id); quote it when contacting support. Null if absent.</summary>
        public string? RequestId { get; internal set; }

        /// <summary>HTTP status code of the response, or null for errors with no HTTP response.</summary>
        public int? StatusCode { get; internal set; }

        /// <summary>
        /// Seconds from the Retry-After response header, or null. Only meaningful for
        /// ERR_RATE_LIMIT.
        /// </summary>
        public int? RetryAfterSeconds { get; internal set; }
    }

    /// <summary>
    /// Exception thrown when authentication fails
    /// </summary>
    public class ShopSavvyAuthenticationException : ShopSavvyApiException
    {
        public ShopSavvyAuthenticationException(string message) : base(message) { }
        public ShopSavvyAuthenticationException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when a resource is not found
    /// </summary>
    public class ShopSavvyNotFoundException : ShopSavvyApiException
    {
        public ShopSavvyNotFoundException(string message) : base(message) { }
        public ShopSavvyNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when request validation fails
    /// </summary>
    public class ShopSavvyValidationException : ShopSavvyApiException
    {
        public ShopSavvyValidationException(string message) : base(message) { }
        public ShopSavvyValidationException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when rate limit is exceeded
    /// </summary>
    public class ShopSavvyRateLimitException : ShopSavvyApiException
    {
        public ShopSavvyRateLimitException(string message) : base(message) { }
        public ShopSavvyRateLimitException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown for ERR_CREDITS_EXHAUSTED (HTTP 429). Do not retry: credits come back
    /// when the billing period resets or the plan is upgraded. Deliberately not a
    /// <see cref="ShopSavvyRateLimitException"/>, so retry-on-rate-limit code cannot loop on it.
    /// </summary>
    public class ShopSavvyCreditsExhaustedException : ShopSavvyApiException
    {
        public ShopSavvyCreditsExhaustedException(string message) : base(message) { }
        public ShopSavvyCreditsExhaustedException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when a network error occurs
    /// </summary>
    public class ShopSavvyNetworkException : ShopSavvyApiException
    {
        public ShopSavvyNetworkException(string message) : base(message) { }
        public ShopSavvyNetworkException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when a request times out
    /// </summary>
    public class ShopSavvyTimeoutException : ShopSavvyApiException
    {
        public ShopSavvyTimeoutException(string message) : base(message) { }
        public ShopSavvyTimeoutException(string message, Exception innerException) : base(message, innerException) { }
    }
}
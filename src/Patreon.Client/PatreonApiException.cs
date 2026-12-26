using System.Globalization;
using System.Net;
using Patreon.Client.JsonApi;

namespace Patreon.Client;

/// <summary>Patreon answered a request with an error.</summary>
public sealed class PatreonApiException : HttpRequestException
{
    /// <summary>Initializes a new instance of the <see cref="PatreonApiException"/> class.</summary>
    public PatreonApiException() { }

    /// <summary>Initializes a new instance of the <see cref="PatreonApiException"/> class.</summary>
    /// <param name="message">What failed.</param>
    public PatreonApiException(string message)
        : base(message) { }

    /// <summary>Initializes a new instance of the <see cref="PatreonApiException"/> class.</summary>
    /// <param name="message">What failed.</param>
    /// <param name="innerException">Why.</param>
    public PatreonApiException(string message, Exception innerException)
        : base(message, innerException) { }

    /// <summary>Initializes a new instance of the <see cref="PatreonApiException"/> class.</summary>
    /// <param name="request">The request, as method and path.</param>
    /// <param name="statusCode">The answer's status.</param>
    /// <param name="errors">What Patreon said about it.</param>
    /// <param name="retryAfter">How long Patreon asks to wait before the next request.</param>
    public PatreonApiException(
        string request,
        HttpStatusCode statusCode,
        IReadOnlyList<JsonApiError> errors,
        TimeSpan? retryAfter = null
    )
        : base(MessageOf(request, statusCode, errors), inner: null, statusCode)
    {
        Errors = errors;
        RetryAfter = retryAfter;
    }

    /// <summary>Gets what Patreon said about the failure; empty when the answer had no readable body.</summary>
    public IReadOnlyList<JsonApiError> Errors { get; } = [];

    /// <summary>
    /// Gets how long to wait before the next request after too many of them, status 429. Patreon blocks an address for
    /// half an hour that keeps sending refused requests.
    /// </summary>
    public TimeSpan? RetryAfter { get; }

    private static string MessageOf(
        string request,
        HttpStatusCode statusCode,
        IReadOnlyList<JsonApiError> errors
    )
    {
        ArgumentNullException.ThrowIfNull(errors);
        string details = string.Join(
            " ",
            errors.Select(static error => error.Detail ?? error.Title ?? error.CodeName)
        );
        return string.Create(
                CultureInfo.InvariantCulture,
                $"Patreon answered {request} with {(int)statusCode} {statusCode}. {details}"
            )
            .TrimEnd();
    }
}

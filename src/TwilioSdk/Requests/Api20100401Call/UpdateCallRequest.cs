using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Call;

/// <summary>
/// The inputs of the UpdateCall operation.
/// </summary>
public sealed record UpdateCallRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Call resource(s) to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Call resource to update
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The absolute URL that returns the TwiML instructions for the call. We will call this URL using the <c>method</c> when the call connects. For more information, see the <see href="https://www.twilio.com/docs/voice/make-calls#specify-a-url-parameter">Url Parameter</see> section in <see href="https://www.twilio.com/docs/voice/make-calls">Making Calls</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// The HTTP method we should use when calling the <c>url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    public Method1? Method { get; init; }

    public CallEnumUpdateStatus? Status { get; init; }

    /// <summary>
    /// The URL that we call using the <c>fallback_method</c> if an error occurs when requesting or executing the TwiML at <c>url</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? FallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method that we should use to request the <c>fallback_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    public FallbackMethod? FallbackMethod { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application. If no <c>status_callback_event</c> is specified, we will send the <c>completed</c> status. If an <c>application_sid</c> parameter is present, this parameter is ignored. URLs must contain a valid hostname (underscores are not permitted).
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use when requesting the <c>status_callback</c> URL. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    public StatusCallbackMethod9? StatusCallbackMethod { get; init; }

    /// <summary>
    /// TwiML instructions for the call Twilio will use without fetching Twiml from url. Twiml and url parameters are mutually exclusive
    /// </summary>
    public string? Twiml { get; init; }

    /// <summary>
    /// The maximum duration of the call in seconds. Constraints depend on account and configuration.
    /// </summary>
    public int? TimeLimit { get; init; }
}

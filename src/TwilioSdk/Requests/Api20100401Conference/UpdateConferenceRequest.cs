using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Conference;

/// <summary>
/// The inputs of the UpdateConference operation.
/// </summary>
public sealed record UpdateConferenceRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Conference resource(s) to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Conference resource to update
    /// </summary>
    public required string Sid { get; init; }

    public ConferenceEnumUpdateStatus? Status { get; init; }

    /// <summary>
    /// The URL we should call to announce something into the conference. The URL may return an MP3 file, a WAV file, or a TwiML document that contains <c>&lt;Play&gt;</c>, <c>&lt;Say&gt;</c>, <c>&lt;Pause&gt;</c>, or <c>&lt;Redirect&gt;</c> verbs.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AnnounceUrl { get; init; }

    /// <summary>
    /// The HTTP method used to call <c>announce_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>
    /// </summary>
    public AnnounceMethod? AnnounceMethod { get; init; }
}

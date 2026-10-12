using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Trigger;

/// <summary>
/// The inputs of the UpdateUsageTrigger operation.
/// </summary>
public sealed record UpdateUsageTriggerRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the UsageTrigger resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the UsageTrigger resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>callback_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>.
    /// </summary>
    public CallbackMethod1? CallbackMethod { get; init; }

    /// <summary>
    /// The URL we should call using <c>callback_method</c> when the trigger fires.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? CallbackUrl { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }
}

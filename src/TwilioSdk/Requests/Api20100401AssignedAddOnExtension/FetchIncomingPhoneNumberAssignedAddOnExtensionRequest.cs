using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AssignedAddOnExtension;

/// <summary>
/// The inputs of the FetchIncomingPhoneNumberAssignedAddOnExtension operation.
/// </summary>
public sealed record FetchIncomingPhoneNumberAssignedAddOnExtensionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Phone Number to which the Add-on is assigned.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public required string ResourceSid { get; init; }

    /// <summary>
    /// The SID that uniquely identifies the assigned Add-on installation.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XE[0-9a-fA-F]{32}$")]
    public required string AssignedAddOnSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XF[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}

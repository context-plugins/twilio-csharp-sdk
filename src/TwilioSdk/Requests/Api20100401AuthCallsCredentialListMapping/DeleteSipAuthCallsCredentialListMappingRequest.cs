using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AuthCallsCredentialListMapping;

/// <summary>
/// The inputs of the DeleteSipAuthCallsCredentialListMapping operation.
/// </summary>
public sealed record DeleteSipAuthCallsCredentialListMappingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the CredentialListMapping resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the SIP domain that contains the resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the CredentialListMapping resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}

using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401CredentialListMapping;

/// <summary>
/// The inputs of the CreateSipCredentialListMapping operation.
/// </summary>
public sealed record CreateSipCredentialListMappingRequest
{
    /// <summary>
    /// The unique id of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies the SIP Domain for which the CredentialList resource will be mapped.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies the CredentialList resource to map to the SIP domain.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CL[0-9a-fA-F]{32}$")]
    public required string CredentialListSid { get; init; }
}

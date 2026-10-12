using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401CredentialList;

/// <summary>
/// The inputs of the DeleteSipCredentialList operation.
/// </summary>
public sealed record DeleteSipCredentialListRequest
{
    /// <summary>
    /// The unique id of the Account that is responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The credential list Sid that uniquely identifies this resource
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}

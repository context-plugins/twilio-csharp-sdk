using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Credential;

/// <summary>
/// The inputs of the FetchSipCredential operation.
/// </summary>
public sealed record FetchSipCredentialRequest
{
    /// <summary>
    /// The unique id of the Account that is responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The unique id that identifies the credential list that contains the desired credential.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CL[0-9a-fA-F]{32}$")]
    public required string CredentialListSid { get; init; }

    /// <summary>
    /// The unique id that identifies the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}

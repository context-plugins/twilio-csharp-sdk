using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Credential;

/// <summary>
/// The inputs of the UpdateSipCredential operation.
/// </summary>
public sealed record UpdateSipCredentialRequest
{
    /// <summary>
    /// The unique id of the Account that is responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The unique id that identifies the credential list that includes this credential.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CL[0-9a-fA-F]{32}$")]
    public required string CredentialListSid { get; init; }

    /// <summary>
    /// The unique id that identifies the resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The password that the username will use when authenticating SIP requests. The password must be a minimum of 12 characters, contain at least 1 digit, and have mixed case. (eg <c>IWasAtSignal2018</c>)
    /// </summary>
    public string? Password { get; init; }
}

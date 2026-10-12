using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Credential;

/// <summary>
/// The inputs of the CreateSipCredential operation.
/// </summary>
public sealed record CreateSipCredentialRequest
{
    /// <summary>
    /// The unique id of the Account that is responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The unique id that identifies the credential list to include the created credential.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CL[0-9a-fA-F]{32}$")]
    public required string CredentialListSid { get; init; }

    /// <summary>
    /// The username that will be passed when authenticating SIP requests. The username should be sent in response to Twilio's challenge of the initial INVITE. It can be up to 32 characters long.
    /// </summary>
    public required string Username { get; init; }

    /// <summary>
    /// The password that the username will use when authenticating SIP requests. The password must be a minimum of 12 characters, contain at least 1 digit, and have mixed case. (eg <c>IWasAtSignal2018</c>)
    /// </summary>
    public required string Password { get; init; }
}

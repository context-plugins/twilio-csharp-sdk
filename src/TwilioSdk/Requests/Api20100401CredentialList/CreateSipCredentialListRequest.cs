using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401CredentialList;

/// <summary>
/// The inputs of the CreateSipCredentialList operation.
/// </summary>
public sealed record CreateSipCredentialListRequest
{
    /// <summary>
    /// The unique id of the Account that is responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// A human readable descriptive text that describes the CredentialList, up to 64 characters long.
    /// </summary>
    public required string FriendlyName { get; init; }
}

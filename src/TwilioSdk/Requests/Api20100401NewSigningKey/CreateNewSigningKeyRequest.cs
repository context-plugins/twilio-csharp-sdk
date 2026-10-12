using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401NewSigningKey;

/// <summary>
/// The inputs of the CreateNewSigningKey operation.
/// </summary>
public sealed record CreateNewSigningKeyRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will be responsible for the new Key resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }
}

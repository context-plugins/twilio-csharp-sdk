using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401SigningKey;

/// <summary>
/// The inputs of the UpdateSigningKey operation.
/// </summary>
public sealed record UpdateSigningKeyRequest
{
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    public string? FriendlyName { get; init; }
}

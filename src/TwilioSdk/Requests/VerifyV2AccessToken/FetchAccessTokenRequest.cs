using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2AccessToken;

/// <summary>
/// The inputs of the FetchAccessToken operation.
/// </summary>
public sealed record FetchAccessTokenRequest
{
    /// <summary>
    /// The unique SID identifier of the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this Access Token.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^YK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}

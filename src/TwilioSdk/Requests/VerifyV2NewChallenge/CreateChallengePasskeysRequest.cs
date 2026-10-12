using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models;

namespace TwilioSdk.Requests.VerifyV2NewChallenge;

/// <summary>
/// The inputs of the CreateChallengePasskeys operation.
/// </summary>
public sealed record CreateChallengePasskeysRequest
{
    /// <summary>
    /// The unique SID identifier of the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    public required CreatePasskeysChallengeRequest Body { get; init; }
}

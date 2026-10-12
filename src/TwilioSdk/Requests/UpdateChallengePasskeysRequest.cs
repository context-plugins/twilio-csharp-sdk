using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models;

namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the UpdateChallengePasskeys operation.
/// </summary>
public sealed record UpdateChallengePasskeysRequest
{
    /// <summary>
    /// The unique SID identifier of the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    public required ApprovePasskeysChallengeRequest Body { get; init; }
}

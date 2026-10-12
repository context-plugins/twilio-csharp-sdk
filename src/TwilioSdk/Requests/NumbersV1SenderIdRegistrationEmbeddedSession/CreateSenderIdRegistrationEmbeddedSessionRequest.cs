using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models;

namespace TwilioSdk.Requests.NumbersV1SenderIdRegistrationEmbeddedSession;

/// <summary>
/// The inputs of the CreateSenderIdRegistrationEmbeddedSession operation.
/// </summary>
public sealed record CreateSenderIdRegistrationEmbeddedSessionRequest
{
    /// <summary>
    /// The unique identifier of the registration (BU-prefixed).
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string BundleSid { get; init; }

    public required NumbersV1CreateEmbeddedSessionRequest Body { get; init; }
}

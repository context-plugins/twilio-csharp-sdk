using TwilioSdk.Models;

namespace TwilioSdk.Requests.NumbersV1SenderIdRegistration;

/// <summary>
/// The inputs of the CreateSenderIdRegistration operation.
/// </summary>
public sealed record CreateSenderIdRegistrationRequest
{
    public required NumbersV1CreateEmbeddedRegistrationRequest Body { get; init; }
}

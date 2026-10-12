using TwilioSdk.Models.OneOf;

namespace TwilioSdk.Requests.MessagingV3TypingIndicator;

/// <summary>
/// The inputs of the CreateV3TypingIndicator operation.
/// </summary>
public sealed record CreateV3TypingIndicatorRequest
{
    public required TypingIndicatorRequest Body { get; init; }
}

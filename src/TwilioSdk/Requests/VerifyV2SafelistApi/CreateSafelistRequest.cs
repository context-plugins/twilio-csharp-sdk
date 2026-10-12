namespace TwilioSdk.Requests.VerifyV2SafelistApi;

/// <summary>
/// The inputs of the CreateSafelist operation.
/// </summary>
public sealed record CreateSafelistRequest
{
    /// <summary>
    /// The phone number to be added in SafeList. Phone numbers must be in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164 format</see>.
    /// </summary>
    public required string PhoneNumber { get; init; }
}

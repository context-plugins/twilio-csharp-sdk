namespace TwilioSdk.Requests.VerifyV2SafelistApi;

/// <summary>
/// The inputs of the DeleteSafelist operation.
/// </summary>
public sealed record DeleteSafelistRequest
{
    /// <summary>
    /// The phone number to be removed from SafeList. Phone numbers must be in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164 format</see>.
    /// </summary>
    public required string PhoneNumber { get; init; }
}

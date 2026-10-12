namespace TwilioSdk.Requests.VerifyV2SafelistApi;

/// <summary>
/// The inputs of the FetchSafelist operation.
/// </summary>
public sealed record FetchSafelistRequest
{
    /// <summary>
    /// The phone number to be fetched from SafeList. Phone numbers must be in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164 format</see>.
    /// </summary>
    public required string PhoneNumber { get; init; }
}

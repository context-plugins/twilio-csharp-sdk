namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the FetchLookupPhoneNumberOverrides operation.
/// </summary>
public sealed record FetchLookupPhoneNumberOverridesRequest
{
    public required string Field { get; init; }

    public required string PhoneNumber { get; init; }
}

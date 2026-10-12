namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the DeleteLookupPhoneNumberOverrides operation.
/// </summary>
public sealed record DeleteLookupPhoneNumberOverridesRequest
{
    public required string Field { get; init; }

    public required string PhoneNumber { get; init; }
}

using TwilioSdk.Models;

namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the UpdateLookupPhoneNumberOverrides operation.
/// </summary>
public sealed record UpdateLookupPhoneNumberOverridesRequest
{
    public required string Field { get; init; }

    public required string PhoneNumber { get; init; }

    public OverridesRequest? Body { get; init; }
}

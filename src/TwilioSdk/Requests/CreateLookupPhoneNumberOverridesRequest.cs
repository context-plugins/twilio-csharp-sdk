using TwilioSdk.Models;

namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the CreateLookupPhoneNumberOverrides operation.
/// </summary>
public sealed record CreateLookupPhoneNumberOverridesRequest
{
    public required string Field { get; init; }

    public required string PhoneNumber { get; init; }

    public OverridesRequest? Body { get; init; }
}

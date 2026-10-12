using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VerifyV2FormApi;

/// <summary>
/// The inputs of the FetchForm operation.
/// </summary>
public sealed record FetchFormRequest
{
    /// <summary>
    /// The Type of this Form. Currently only <c>form-push</c> is supported.
    /// </summary>
    public required FormEnumFormTypes FormType { get; init; }
}

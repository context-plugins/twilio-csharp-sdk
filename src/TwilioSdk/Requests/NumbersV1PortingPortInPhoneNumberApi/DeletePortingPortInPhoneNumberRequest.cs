using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV1PortingPortInPhoneNumberApi;

/// <summary>
/// The inputs of the DeletePortingPortInPhoneNumber operation.
/// </summary>
public sealed record DeletePortingPortInPhoneNumberRequest
{
    /// <summary>
    /// The SID of the Port In request. This is a unique identifier of the port in request.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KW[0-9a-fA-F]{32}$")]
    public required string PortInRequestSid { get; init; }

    /// <summary>
    /// The SID of the Port In request phone number. This is a unique identifier of the phone number.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PU[0-9a-fA-F]{32}$")]
    public required string PhoneNumberSid { get; init; }
}

using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV1PortingPortInApi;

/// <summary>
/// The inputs of the DeletePortingPortIn operation.
/// </summary>
public sealed record DeletePortingPortInRequest
{
    /// <summary>
    /// The SID of the Port In request. This is a unique identifier of the port in request.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KW[0-9a-fA-F]{32}$")]
    public required string PortInRequestSid { get; init; }
}

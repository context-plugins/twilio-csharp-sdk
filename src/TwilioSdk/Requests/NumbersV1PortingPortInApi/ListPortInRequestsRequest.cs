using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.NumbersV1PortingPortInApi;

/// <summary>
/// The inputs of the ListPortInRequests operation.
/// </summary>
public sealed record ListPortInRequestsRequest
{
    /// <summary>
    /// Page start token, if null then it will start from the beginning
    /// </summary>
    public string? Token { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Size { get; init; } = 20;

    /// <summary>
    /// Filter by Port in request SID, supports multiple values separated by comma
    /// </summary>
    public string? PortInRequestSid { get; init; }

    /// <summary>
    /// Filter by Port In request status
    /// </summary>
    public string? PortInRequestStatus { get; init; }

    /// <summary>
    /// Find all created before a certain date
    /// </summary>
    public string? CreatedBefore { get; init; }

    /// <summary>
    /// Find all created after a certain date
    /// </summary>
    public string? CreatedAfter { get; init; }
}

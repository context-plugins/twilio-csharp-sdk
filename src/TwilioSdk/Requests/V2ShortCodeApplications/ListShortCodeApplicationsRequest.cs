using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.V2ShortCodeApplications;

/// <summary>
/// The inputs of the ListShortCodeApplications operation.
/// </summary>
public sealed record ListShortCodeApplicationsRequest
{
    /// <summary>
    /// The Account SID to filter by.
    /// </summary>
    public string? AccountSid { get; init; }

    /// <summary>
    /// The ISO country to filter by.
    /// </summary>
    public string? IsoCountry { get; init; }

    /// <summary>
    /// The application status to filter by.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// The friendly name to filter by.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The application SID to filter by.
    /// </summary>
    public string? Sid { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 50.
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int? PageSize { get; init; }

    /// <summary>
    /// The current page.
    /// </summary>
    public int Page { get; init; } = 0;
}

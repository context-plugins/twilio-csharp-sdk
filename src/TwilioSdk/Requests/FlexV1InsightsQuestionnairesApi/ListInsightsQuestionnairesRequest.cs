using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesApi;

/// <summary>
/// The inputs of the ListInsightsQuestionnaires operation.
/// </summary>
public sealed record ListInsightsQuestionnairesRequest
{
    /// <summary>
    /// Flag indicating whether to include inactive questionnaires or not
    /// </summary>
    public bool? IncludeInactive { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }

    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}

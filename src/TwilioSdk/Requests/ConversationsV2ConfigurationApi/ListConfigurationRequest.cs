using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV2ConfigurationApi;

/// <summary>
/// The inputs of the ListConfiguration operation.
/// </summary>
public sealed record ListConfigurationRequest
{
    /// <summary>
    /// Maximum number of items to return in a single response
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int PageSize { get; init; } = 50;

    /// <summary>
    /// A URL-safe, base64-encoded token representing the page of results to return
    /// </summary>
    public string? PageToken { get; init; }

    /// <summary>
    /// Filter configurations by Memory Store ID
    /// </summary>
    [RegularExpression("^mem_(store|service)_[0-7][0-9a-z]{25}$")]
    public string? MemoryStoreId { get; init; }
}

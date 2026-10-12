using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.MessagingV2ChannelsSender;

/// <summary>
/// The inputs of the ListChannelsSender operation.
/// </summary>
public sealed record ListChannelsSenderRequest
{
    public required string Channel { get; init; }

    /// <summary>
    /// The number of items to return per page. For WhatsApp, the default is <c>20</c>.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long PageSize { get; init; } = 50L;

    /// <summary>
    /// The page index. Use only for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}

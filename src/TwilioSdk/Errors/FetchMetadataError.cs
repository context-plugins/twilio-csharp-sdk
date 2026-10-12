using System.Threading.Tasks;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Models;
using TwilioSdk.Models;

namespace TwilioSdk.Errors;

public sealed class FetchMetadataError : ApiError
{
    private readonly Optional<V3InsightsDomainsConversationsMetadata400Error1> _v3InsightsDomainsConversationsMetadata400Error1Value;

    private readonly Optional<V3InsightsDomainsConversationsMetadata429Error1> _v3InsightsDomainsConversationsMetadata429Error1Value;

    private readonly Optional<V3InsightsDomainsConversationsMetadata500Error1> _v3InsightsDomainsConversationsMetadata500Error1Value;

    private FetchMetadataError(Optional<V3InsightsDomainsConversationsMetadata400Error1> v3InsightsDomainsConversationsMetadata400Error1Value,
        Optional<V3InsightsDomainsConversationsMetadata429Error1> v3InsightsDomainsConversationsMetadata429Error1Value,
        Optional<V3InsightsDomainsConversationsMetadata500Error1> v3InsightsDomainsConversationsMetadata500Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _v3InsightsDomainsConversationsMetadata400Error1Value = v3InsightsDomainsConversationsMetadata400Error1Value;
        _v3InsightsDomainsConversationsMetadata429Error1Value = v3InsightsDomainsConversationsMetadata429Error1Value;
        _v3InsightsDomainsConversationsMetadata500Error1Value = v3InsightsDomainsConversationsMetadata500Error1Value;
    }

    private static FetchMetadataError AsV3InsightsDomainsConversationsMetadata400Error1(V3InsightsDomainsConversationsMetadata400Error1 value) =>
        new(Optional<V3InsightsDomainsConversationsMetadata400Error1>.Some(value), default, default, default);

    private static FetchMetadataError AsV3InsightsDomainsConversationsMetadata429Error1(V3InsightsDomainsConversationsMetadata429Error1 value) =>
        new(default, Optional<V3InsightsDomainsConversationsMetadata429Error1>.Some(value), default, default);

    private static FetchMetadataError AsV3InsightsDomainsConversationsMetadata500Error1(V3InsightsDomainsConversationsMetadata500Error1 value) =>
        new(default, default, Optional<V3InsightsDomainsConversationsMetadata500Error1>.Some(value), default);

    private static FetchMetadataError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetV3InsightsDomainsConversationsMetadata400Error1(out V3InsightsDomainsConversationsMetadata400Error1 value) =>
        _v3InsightsDomainsConversationsMetadata400Error1Value.TryGetValue(out value);

    public bool TryGetV3InsightsDomainsConversationsMetadata429Error1(out V3InsightsDomainsConversationsMetadata429Error1 value) =>
        _v3InsightsDomainsConversationsMetadata429Error1Value.TryGetValue(out value);

    public bool TryGetV3InsightsDomainsConversationsMetadata500Error1(out V3InsightsDomainsConversationsMetadata500Error1 value) =>
        _v3InsightsDomainsConversationsMetadata500Error1Value.TryGetValue(out value);

    private static Task<FetchMetadataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<V3InsightsDomainsConversationsMetadata400Error1>().As(
                AsV3InsightsDomainsConversationsMetadata400Error1),
            429 => response.Json<V3InsightsDomainsConversationsMetadata429Error1>().As(
                AsV3InsightsDomainsConversationsMetadata429Error1),
            500 => response.Json<V3InsightsDomainsConversationsMetadata500Error1>().As(
                AsV3InsightsDomainsConversationsMetadata500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<FetchMetadataError> Response { get; } = new(Create);
}

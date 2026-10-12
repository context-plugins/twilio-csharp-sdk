using System.Threading.Tasks;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Models;
using TwilioSdk.Models;

namespace TwilioSdk.Errors;

public sealed class CreateQueryResultsError : ApiError
{
    private readonly Optional<V3InsightsDomainsConversationsQuery400Error1> _v3InsightsDomainsConversationsQuery400Error1Value;

    private readonly Optional<V3InsightsDomainsConversationsQuery429Error1> _v3InsightsDomainsConversationsQuery429Error1Value;

    private readonly Optional<V3InsightsDomainsConversationsQuery500Error1> _v3InsightsDomainsConversationsQuery500Error1Value;

    private CreateQueryResultsError(Optional<V3InsightsDomainsConversationsQuery400Error1> v3InsightsDomainsConversationsQuery400Error1Value,
        Optional<V3InsightsDomainsConversationsQuery429Error1> v3InsightsDomainsConversationsQuery429Error1Value,
        Optional<V3InsightsDomainsConversationsQuery500Error1> v3InsightsDomainsConversationsQuery500Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _v3InsightsDomainsConversationsQuery400Error1Value = v3InsightsDomainsConversationsQuery400Error1Value;
        _v3InsightsDomainsConversationsQuery429Error1Value = v3InsightsDomainsConversationsQuery429Error1Value;
        _v3InsightsDomainsConversationsQuery500Error1Value = v3InsightsDomainsConversationsQuery500Error1Value;
    }

    private static CreateQueryResultsError AsV3InsightsDomainsConversationsQuery400Error1(V3InsightsDomainsConversationsQuery400Error1 value) =>
        new(Optional<V3InsightsDomainsConversationsQuery400Error1>.Some(value), default, default, default);

    private static CreateQueryResultsError AsV3InsightsDomainsConversationsQuery429Error1(V3InsightsDomainsConversationsQuery429Error1 value) =>
        new(default, Optional<V3InsightsDomainsConversationsQuery429Error1>.Some(value), default, default);

    private static CreateQueryResultsError AsV3InsightsDomainsConversationsQuery500Error1(V3InsightsDomainsConversationsQuery500Error1 value) =>
        new(default, default, Optional<V3InsightsDomainsConversationsQuery500Error1>.Some(value), default);

    private static CreateQueryResultsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetV3InsightsDomainsConversationsQuery400Error1(out V3InsightsDomainsConversationsQuery400Error1 value) =>
        _v3InsightsDomainsConversationsQuery400Error1Value.TryGetValue(out value);

    public bool TryGetV3InsightsDomainsConversationsQuery429Error1(out V3InsightsDomainsConversationsQuery429Error1 value) =>
        _v3InsightsDomainsConversationsQuery429Error1Value.TryGetValue(out value);

    public bool TryGetV3InsightsDomainsConversationsQuery500Error1(out V3InsightsDomainsConversationsQuery500Error1 value) =>
        _v3InsightsDomainsConversationsQuery500Error1Value.TryGetValue(out value);

    private static Task<CreateQueryResultsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<V3InsightsDomainsConversationsQuery400Error1>().As(
                AsV3InsightsDomainsConversationsQuery400Error1),
            429 => response.Json<V3InsightsDomainsConversationsQuery429Error1>().As(
                AsV3InsightsDomainsConversationsQuery429Error1),
            500 => response.Json<V3InsightsDomainsConversationsQuery500Error1>().As(
                AsV3InsightsDomainsConversationsQuery500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateQueryResultsError> Response { get; } = new(Create);
}

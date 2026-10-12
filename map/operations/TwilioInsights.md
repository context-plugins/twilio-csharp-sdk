<!-- Generated file — do not edit; regenerated with the SDK. -->

# TwilioInsights — operations

Accessor: `client.TwilioInsights` · Source: `src/TwilioSdk/Api/TwilioInsights.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQueryResults

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateQueryResults(CreateQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`
- **Returns**: `InsightsQueryResponse`
- **Error**: `ApiException<CreateQueryResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV3InsightsDomainsConversationsQuery400Error1(out V3InsightsDomainsConversationsQuery400Error1)` [400] · `TryGetV3InsightsDomainsConversationsQuery429Error1(out V3InsightsDomainsConversationsQuery429Error1)` [429] · `TryGetV3InsightsDomainsConversationsQuery500Error1(out V3InsightsDomainsConversationsQuery500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueryResultsRequest` | `src/TwilioSdk/Requests/TwilioInsights/CreateQueryResultsRequest.cs` |
| `InsightsQueryRequest` | `src/TwilioSdk/Models/InsightsQueryRequest.cs` |
| `InsightsQueryResponse` | `src/TwilioSdk/Models/InsightsQueryResponse.cs` |
| `CreateQueryResultsError` | `src/TwilioSdk/Errors/CreateQueryResultsError.cs` |
| `V3InsightsDomainsConversationsQuery400Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsQuery400Error1.cs` |
| `V3InsightsDomainsConversationsQuery429Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsQuery429Error1.cs` |
| `V3InsightsDomainsConversationsQuery500Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsQuery500Error1.cs` |

### FetchMetadata

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchMetadata(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InsightsMetadataResponse`
- **Error**: `ApiException<FetchMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetV3InsightsDomainsConversationsMetadata400Error1(out V3InsightsDomainsConversationsMetadata400Error1)` [400] · `TryGetV3InsightsDomainsConversationsMetadata429Error1(out V3InsightsDomainsConversationsMetadata429Error1)` [429] · `TryGetV3InsightsDomainsConversationsMetadata500Error1(out V3InsightsDomainsConversationsMetadata500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `InsightsMetadataResponse` | `src/TwilioSdk/Models/InsightsMetadataResponse.cs` |
| `FetchMetadataError` | `src/TwilioSdk/Errors/FetchMetadataError.cs` |
| `V3InsightsDomainsConversationsMetadata400Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsMetadata400Error1.cs` |
| `V3InsightsDomainsConversationsMetadata429Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsMetadata429Error1.cs` |
| `V3InsightsDomainsConversationsMetadata500Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsMetadata500Error1.cs` |

### FetchQueryResults

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchQueryResults(FetchQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PageToken`
- **Query params (wire ← C#)**: `pageToken` ← `PageToken`
- **Returns**: `InsightsQueryResponse`
- **Error**: `ApiException<FetchQueryResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV3InsightsDomainsConversationsQuery400Error1(out V3InsightsDomainsConversationsQuery400Error1)` [400] · `TryGetV3InsightsDomainsConversationsQuery429Error1(out V3InsightsDomainsConversationsQuery429Error1)` [429] · `TryGetV3InsightsDomainsConversationsQuery500Error1(out V3InsightsDomainsConversationsQuery500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchQueryResultsRequest` | `src/TwilioSdk/Requests/TwilioInsights/FetchQueryResultsRequest.cs` |
| `InsightsQueryResponse` | `src/TwilioSdk/Models/InsightsQueryResponse.cs` |
| `FetchQueryResultsError` | `src/TwilioSdk/Errors/FetchQueryResultsError.cs` |
| `V3InsightsDomainsConversationsQuery400Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsQuery400Error1.cs` |
| `V3InsightsDomainsConversationsQuery429Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsQuery429Error1.cs` |
| `V3InsightsDomainsConversationsQuery500Error1` | `src/TwilioSdk/Models/V3InsightsDomainsConversationsQuery500Error1.cs` |


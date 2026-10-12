<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InsightsConversationsApi — operations

Accessor: `client.FlexV1InsightsConversationsApi` · Source: `src/TwilioSdk/Api/FlexV1InsightsConversationsApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListInsightsConversations

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInsightsConversations(ListInsightsConversationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `SegmentId` ← `SegmentId`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInsightsConversationsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInsightsConversationsRequest` | `src/TwilioSdk/Requests/FlexV1InsightsConversationsApi/ListInsightsConversationsRequest.cs` |
| `ListInsightsConversationsResponse` | `src/TwilioSdk/Models/ListInsightsConversationsResponse.cs` |


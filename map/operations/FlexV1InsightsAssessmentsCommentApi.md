<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InsightsAssessmentsCommentApi — operations

Accessor: `client.FlexV1InsightsAssessmentsCommentApi` · Source: `src/TwilioSdk/Api/FlexV1InsightsAssessmentsCommentApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInsightsAssessmentsComment

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInsightsAssessmentsComment(CreateInsightsAssessmentsCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategoryId`, `CategoryName`, `Comment`, `SegmentId`, `AgentId`, `Offset`
- **Returns**: `FlexV1InsightsAssessmentsComment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInsightsAssessmentsCommentRequest` | `src/TwilioSdk/Requests/FlexV1InsightsAssessmentsCommentApi/CreateInsightsAssessmentsCommentRequest.cs` |
| `FlexV1InsightsAssessmentsComment` | `src/TwilioSdk/Models/FlexV1InsightsAssessmentsComment.cs` |

### ListInsightsAssessmentsComment

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInsightsAssessmentsComment(ListInsightsAssessmentsCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `SegmentId` ← `SegmentId`, `AgentId` ← `AgentId`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInsightsAssessmentsCommentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInsightsAssessmentsCommentRequest` | `src/TwilioSdk/Requests/FlexV1InsightsAssessmentsCommentApi/ListInsightsAssessmentsCommentRequest.cs` |
| `ListInsightsAssessmentsCommentResponse` | `src/TwilioSdk/Models/ListInsightsAssessmentsCommentResponse.cs` |


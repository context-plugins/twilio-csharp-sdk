<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1Engagement — operations

Accessor: `client.StudioV1Engagement` · Source: `src/TwilioSdk/Api/StudioV1Engagement.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEngagement

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateEngagement(CreateEngagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `To`, `From`
- **Returns**: `StudioV1FlowEngagement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateEngagementRequest` | `src/TwilioSdk/Requests/StudioV1Engagement/CreateEngagementRequest.cs` |
| `StudioV1FlowEngagement` | `src/TwilioSdk/Models/StudioV1FlowEngagement.cs` |

### DeleteEngagement

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteEngagement(DeleteEngagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteEngagementRequest` | `src/TwilioSdk/Requests/StudioV1Engagement/DeleteEngagementRequest.cs` |

### FetchEngagement

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEngagement(FetchEngagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`
- **Returns**: `StudioV1FlowEngagement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEngagementRequest` | `src/TwilioSdk/Requests/StudioV1Engagement/FetchEngagementRequest.cs` |
| `StudioV1FlowEngagement` | `src/TwilioSdk/Models/StudioV1FlowEngagement.cs` |

### ListEngagement

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEngagement(ListEngagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEngagementResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEngagementRequest` | `src/TwilioSdk/Requests/StudioV1Engagement/ListEngagementRequest.cs` |
| `ListEngagementResponse` | `src/TwilioSdk/Models/ListEngagementResponse.cs` |


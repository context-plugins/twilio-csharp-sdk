<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1FlowApi — operations

Accessor: `client.StudioV1FlowApi` · Source: `src/TwilioSdk/Api/StudioV1FlowApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteFlow

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteFlow(DeleteFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFlowRequest` | `src/TwilioSdk/Requests/StudioV1FlowApi/DeleteFlowRequest.cs` |

### FetchFlow

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchFlow(FetchFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `StudioV1Flow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchFlowRequest` | `src/TwilioSdk/Requests/StudioV1FlowApi/FetchFlowRequest.cs` |
| `StudioV1Flow` | `src/TwilioSdk/Models/StudioV1Flow.cs` |

### ListFlow

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListFlow(ListFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListFlowResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFlowRequest` | `src/TwilioSdk/Requests/StudioV1FlowApi/ListFlowRequest.cs` |
| `ListFlowResponse` | `src/TwilioSdk/Models/ListFlowResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2FlowRevision — operations

Accessor: `client.StudioV2FlowRevision` · Source: `src/TwilioSdk/Api/StudioV2FlowRevision.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchFlowRevision

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchFlowRevision(FetchFlowRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `Revision`
- **Returns**: `StudioV2FlowFlowRevision`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchFlowRevisionRequest` | `src/TwilioSdk/Requests/StudioV2FlowRevision/FetchFlowRevisionRequest.cs` |
| `StudioV2FlowFlowRevision` | `src/TwilioSdk/Models/StudioV2FlowFlowRevision.cs` |

### ListFlowRevision

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListFlowRevision(ListFlowRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListFlowRevisionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFlowRevisionRequest` | `src/TwilioSdk/Requests/StudioV2FlowRevision/ListFlowRevisionRequest.cs` |
| `ListFlowRevisionResponse` | `src/TwilioSdk/Models/ListFlowRevisionResponse.cs` |


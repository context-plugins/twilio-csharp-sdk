<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2FlowApi — operations

Accessor: `client.StudioV2FlowApi` · Source: `src/TwilioSdk/Api/StudioV2FlowApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFlow

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateFlow(CreateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Status`, `Definition`
- **Returns**: `StudioV2Flow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateFlowRequest` | `src/TwilioSdk/Requests/StudioV2FlowApi/CreateFlowRequest.cs` |
| `FlowEnumStatus` | `src/TwilioSdk/Models/Enums/FlowEnumStatus.cs` |
| `StudioV2Flow` | `src/TwilioSdk/Models/StudioV2Flow.cs` |

### DeleteFlow2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteFlow2(DeleteFlow2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFlow2Request` | `src/TwilioSdk/Requests/StudioV2FlowApi/DeleteFlow2Request.cs` |

### FetchFlow2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchFlow2(FetchFlow2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `StudioV2Flow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchFlow2Request` | `src/TwilioSdk/Requests/StudioV2FlowApi/FetchFlow2Request.cs` |
| `StudioV2Flow` | `src/TwilioSdk/Models/StudioV2Flow.cs` |

### ListFlow2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListFlow2(ListFlow2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListFlowResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFlow2Request` | `src/TwilioSdk/Requests/StudioV2FlowApi/ListFlow2Request.cs` |
| `ListFlowResponse1` | `src/TwilioSdk/Models/ListFlowResponse1.cs` |

### UpdateFlow

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateFlow(UpdateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `Status`
- **Returns**: `StudioV2Flow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateFlowRequest` | `src/TwilioSdk/Requests/StudioV2FlowApi/UpdateFlowRequest.cs` |
| `FlowEnumStatus` | `src/TwilioSdk/Models/Enums/FlowEnumStatus.cs` |
| `StudioV2Flow` | `src/TwilioSdk/Models/StudioV2Flow.cs` |


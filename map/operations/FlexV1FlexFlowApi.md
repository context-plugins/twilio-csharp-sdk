<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1FlexFlowApi — operations

Accessor: `client.FlexV1FlexFlowApi` · Source: `src/TwilioSdk/Api/FlexV1FlexFlowApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFlexFlow

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateFlexFlow(CreateFlexFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `ChatServiceSid`, `ChannelType`
- **Returns**: `FlexV1FlexFlow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateFlexFlowRequest` | `src/TwilioSdk/Requests/FlexV1FlexFlowApi/CreateFlexFlowRequest.cs` |
| `FlexFlowEnumChannelType` | `src/TwilioSdk/Models/Enums/FlexFlowEnumChannelType.cs` |
| `FlexFlowEnumIntegrationType` | `src/TwilioSdk/Models/Enums/FlexFlowEnumIntegrationType.cs` |
| `FlexV1FlexFlow` | `src/TwilioSdk/Models/FlexV1FlexFlow.cs` |

### DeleteFlexFlow

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteFlexFlow(DeleteFlexFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFlexFlowRequest` | `src/TwilioSdk/Requests/FlexV1FlexFlowApi/DeleteFlexFlowRequest.cs` |

### FetchFlexFlow

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchFlexFlow(FetchFlexFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1FlexFlow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchFlexFlowRequest` | `src/TwilioSdk/Requests/FlexV1FlexFlowApi/FetchFlexFlowRequest.cs` |
| `FlexV1FlexFlow` | `src/TwilioSdk/Models/FlexV1FlexFlow.cs` |

### ListFlexFlow

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListFlexFlow(ListFlexFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListFlexFlowResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFlexFlowRequest` | `src/TwilioSdk/Requests/FlexV1FlexFlowApi/ListFlexFlowRequest.cs` |
| `ListFlexFlowResponse` | `src/TwilioSdk/Models/ListFlexFlowResponse.cs` |

### UpdateFlexFlow

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateFlexFlow(UpdateFlexFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1FlexFlow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateFlexFlowRequest` | `src/TwilioSdk/Requests/FlexV1FlexFlowApi/UpdateFlexFlowRequest.cs` |
| `FlexFlowEnumChannelType` | `src/TwilioSdk/Models/Enums/FlexFlowEnumChannelType.cs` |
| `FlexFlowEnumIntegrationType` | `src/TwilioSdk/Models/Enums/FlexFlowEnumIntegrationType.cs` |
| `FlexV1FlexFlow` | `src/TwilioSdk/Models/FlexV1FlexFlow.cs` |


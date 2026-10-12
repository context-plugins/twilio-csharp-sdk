<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1WebChannelApi — operations

Accessor: `client.FlexV1WebChannelApi` · Source: `src/TwilioSdk/Api/FlexV1WebChannelApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateWebChannel(CreateWebChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlexFlowSid`, `Identity`, `CustomerFriendlyName`, `ChatFriendlyName`
- **Returns**: `FlexV1WebChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateWebChannelRequest` | `src/TwilioSdk/Requests/FlexV1WebChannelApi/CreateWebChannelRequest.cs` |
| `FlexV1WebChannel` | `src/TwilioSdk/Models/FlexV1WebChannel.cs` |

### DeleteWebChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteWebChannel(DeleteWebChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteWebChannelRequest` | `src/TwilioSdk/Requests/FlexV1WebChannelApi/DeleteWebChannelRequest.cs` |

### FetchWebChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWebChannel(FetchWebChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1WebChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWebChannelRequest` | `src/TwilioSdk/Requests/FlexV1WebChannelApi/FetchWebChannelRequest.cs` |
| `FlexV1WebChannel` | `src/TwilioSdk/Models/FlexV1WebChannel.cs` |

### ListWebChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListWebChannel(ListWebChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListWebChannelResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWebChannelRequest` | `src/TwilioSdk/Requests/FlexV1WebChannelApi/ListWebChannelRequest.cs` |
| `ListWebChannelResponse` | `src/TwilioSdk/Models/ListWebChannelResponse.cs` |

### UpdateWebChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateWebChannel(UpdateWebChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1WebChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateWebChannelRequest` | `src/TwilioSdk/Requests/FlexV1WebChannelApi/UpdateWebChannelRequest.cs` |
| `WebChannelEnumChatStatus` | `src/TwilioSdk/Models/Enums/WebChannelEnumChatStatus.cs` |
| `FlexV1WebChannel` | `src/TwilioSdk/Models/FlexV1WebChannel.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1ChannelApi — operations

Accessor: `client.FlexV1ChannelApi` · Source: `src/TwilioSdk/Api/FlexV1ChannelApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateChannel(CreateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlexFlowSid`, `Identity`, `ChatUserFriendlyName`, `ChatFriendlyName`
- **Returns**: `FlexV1Channel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateChannelRequest` | `src/TwilioSdk/Requests/FlexV1ChannelApi/CreateChannelRequest.cs` |
| `FlexV1Channel` | `src/TwilioSdk/Models/FlexV1Channel.cs` |

### DeleteChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteChannel(DeleteChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteChannelRequest` | `src/TwilioSdk/Requests/FlexV1ChannelApi/DeleteChannelRequest.cs` |

### FetchChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchChannel(FetchChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1Channel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchChannelRequest` | `src/TwilioSdk/Requests/FlexV1ChannelApi/FetchChannelRequest.cs` |
| `FlexV1Channel` | `src/TwilioSdk/Models/FlexV1Channel.cs` |

### ListChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListChannel(ListChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListChannelResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListChannelRequest` | `src/TwilioSdk/Requests/FlexV1ChannelApi/ListChannelRequest.cs` |
| `ListChannelResponse` | `src/TwilioSdk/Models/ListChannelResponse.cs` |


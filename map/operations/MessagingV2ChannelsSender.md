<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV2ChannelsSender — operations

Accessor: `client.MessagingV2ChannelsSender` · Source: `src/TwilioSdk/Api/MessagingV2ChannelsSender.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChannelsSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateChannelsSender(CreateChannelsSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `MessagingV2ChannelsSenderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateChannelsSenderRequest` | `src/TwilioSdk/Requests/MessagingV2ChannelsSender/CreateChannelsSenderRequest.cs` |
| `MessagingV2ChannelsSenderRequestsCreate` | `src/TwilioSdk/Models/MessagingV2ChannelsSenderRequestsCreate.cs` |
| `MessagingV2ChannelsSenderResponse` | `src/TwilioSdk/Models/MessagingV2ChannelsSenderResponse.cs` |

### DeleteChannelsSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteChannelsSender(DeleteChannelsSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteChannelsSenderRequest` | `src/TwilioSdk/Requests/MessagingV2ChannelsSender/DeleteChannelsSenderRequest.cs` |

### FetchChannelsSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchChannelsSender(FetchChannelsSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV2ChannelsSenderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchChannelsSenderRequest` | `src/TwilioSdk/Requests/MessagingV2ChannelsSender/FetchChannelsSenderRequest.cs` |
| `MessagingV2ChannelsSenderResponse` | `src/TwilioSdk/Models/MessagingV2ChannelsSenderResponse.cs` |

### ListChannelsSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListChannelsSender(ListChannelsSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Channel`
- **Query params (wire ← C#)**: `Channel` ← `Channel`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListChannelsSenderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListChannelsSenderRequest` | `src/TwilioSdk/Requests/MessagingV2ChannelsSender/ListChannelsSenderRequest.cs` |
| `ListChannelsSenderResponse` | `src/TwilioSdk/Models/ListChannelsSenderResponse.cs` |

### UpdateChannelsSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateChannelsSender(UpdateChannelsSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV2ChannelsSenderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateChannelsSenderRequest` | `src/TwilioSdk/Requests/MessagingV2ChannelsSender/UpdateChannelsSenderRequest.cs` |
| `MessagingV2ChannelsSenderRequestsUpdate` | `src/TwilioSdk/Models/MessagingV2ChannelsSenderRequestsUpdate.cs` |
| `MessagingV2ChannelsSenderResponse` | `src/TwilioSdk/Models/MessagingV2ChannelsSenderResponse.cs` |


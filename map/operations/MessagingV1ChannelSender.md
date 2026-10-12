<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1ChannelSender — operations

Accessor: `client.MessagingV1ChannelSender` · Source: `src/TwilioSdk/Api/MessagingV1ChannelSender.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChannelSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateChannelSender(CreateChannelSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`, `Sid`
- **Returns**: `MessagingV1ServiceChannelSender`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateChannelSenderRequest` | `src/TwilioSdk/Requests/MessagingV1ChannelSender/CreateChannelSenderRequest.cs` |
| `MessagingV1ServiceChannelSender` | `src/TwilioSdk/Models/MessagingV1ServiceChannelSender.cs` |

### DeleteChannelSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteChannelSender(DeleteChannelSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteChannelSenderRequest` | `src/TwilioSdk/Requests/MessagingV1ChannelSender/DeleteChannelSenderRequest.cs` |

### FetchChannelSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchChannelSender(FetchChannelSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`, `Sid`
- **Returns**: `MessagingV1ServiceChannelSender`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchChannelSenderRequest` | `src/TwilioSdk/Requests/MessagingV1ChannelSender/FetchChannelSenderRequest.cs` |
| `MessagingV1ServiceChannelSender` | `src/TwilioSdk/Models/MessagingV1ServiceChannelSender.cs` |

### ListChannelSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListChannelSender(ListChannelSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListChannelSenderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListChannelSenderRequest` | `src/TwilioSdk/Requests/MessagingV1ChannelSender/ListChannelSenderRequest.cs` |
| `ListChannelSenderResponse` | `src/TwilioSdk/Models/ListChannelSenderResponse.cs` |


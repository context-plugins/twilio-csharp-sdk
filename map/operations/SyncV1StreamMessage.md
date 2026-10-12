<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1StreamMessage — operations

Accessor: `client.SyncV1StreamMessage` · Source: `src/TwilioSdk/Api/SyncV1StreamMessage.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStreamMessage

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateStreamMessage(CreateStreamMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `StreamSid`, `Data`
- **Returns**: `SyncV1ServiceSyncStreamStreamMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateStreamMessageRequest` | `src/TwilioSdk/Requests/SyncV1StreamMessage/CreateStreamMessageRequest.cs` |
| `SyncV1ServiceSyncStreamStreamMessage` | `src/TwilioSdk/Models/SyncV1ServiceSyncStreamStreamMessage.cs` |


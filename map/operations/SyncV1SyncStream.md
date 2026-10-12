<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1SyncStream — operations

Accessor: `client.SyncV1SyncStream` · Source: `src/TwilioSdk/Api/SyncV1SyncStream.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSyncStream

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSyncStream(CreateSyncStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Returns**: `SyncV1ServiceSyncStream`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSyncStreamRequest` | `src/TwilioSdk/Requests/SyncV1SyncStream/CreateSyncStreamRequest.cs` |
| `SyncV1ServiceSyncStream` | `src/TwilioSdk/Models/SyncV1ServiceSyncStream.cs` |

### DeleteSyncStream

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSyncStream(DeleteSyncStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSyncStreamRequest` | `src/TwilioSdk/Requests/SyncV1SyncStream/DeleteSyncStreamRequest.cs` |

### FetchSyncStream

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSyncStream(FetchSyncStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceSyncStream`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSyncStreamRequest` | `src/TwilioSdk/Requests/SyncV1SyncStream/FetchSyncStreamRequest.cs` |
| `SyncV1ServiceSyncStream` | `src/TwilioSdk/Models/SyncV1ServiceSyncStream.cs` |

### ListSyncStream

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSyncStream(ListSyncStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSyncStreamResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSyncStreamRequest` | `src/TwilioSdk/Requests/SyncV1SyncStream/ListSyncStreamRequest.cs` |
| `ListSyncStreamResponse` | `src/TwilioSdk/Models/ListSyncStreamResponse.cs` |

### UpdateSyncStream

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSyncStream(UpdateSyncStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceSyncStream`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSyncStreamRequest` | `src/TwilioSdk/Requests/SyncV1SyncStream/UpdateSyncStreamRequest.cs` |
| `SyncV1ServiceSyncStream` | `src/TwilioSdk/Models/SyncV1ServiceSyncStream.cs` |


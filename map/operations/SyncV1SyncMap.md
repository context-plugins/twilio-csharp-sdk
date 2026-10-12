<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1SyncMap — operations

Accessor: `client.SyncV1SyncMap` · Source: `src/TwilioSdk/Api/SyncV1SyncMap.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSyncMap

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSyncMap(CreateSyncMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Returns**: `SyncV1ServiceSyncMap`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSyncMapRequest` | `src/TwilioSdk/Requests/SyncV1SyncMap/CreateSyncMapRequest.cs` |
| `SyncV1ServiceSyncMap` | `src/TwilioSdk/Models/SyncV1ServiceSyncMap.cs` |

### DeleteSyncMap

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSyncMap(DeleteSyncMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSyncMapRequest` | `src/TwilioSdk/Requests/SyncV1SyncMap/DeleteSyncMapRequest.cs` |

### FetchSyncMap

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSyncMap(FetchSyncMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceSyncMap`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSyncMapRequest` | `src/TwilioSdk/Requests/SyncV1SyncMap/FetchSyncMapRequest.cs` |
| `SyncV1ServiceSyncMap` | `src/TwilioSdk/Models/SyncV1ServiceSyncMap.cs` |

### ListSyncMap

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSyncMap(ListSyncMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSyncMapResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSyncMapRequest` | `src/TwilioSdk/Requests/SyncV1SyncMap/ListSyncMapRequest.cs` |
| `ListSyncMapResponse` | `src/TwilioSdk/Models/ListSyncMapResponse.cs` |

### UpdateSyncMap

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSyncMap(UpdateSyncMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceSyncMap`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSyncMapRequest` | `src/TwilioSdk/Requests/SyncV1SyncMap/UpdateSyncMapRequest.cs` |
| `SyncV1ServiceSyncMap` | `src/TwilioSdk/Models/SyncV1ServiceSyncMap.cs` |


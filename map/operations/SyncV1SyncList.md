<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1SyncList — operations

Accessor: `client.SyncV1SyncList` · Source: `src/TwilioSdk/Api/SyncV1SyncList.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSyncList

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSyncList(CreateSyncListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Returns**: `SyncV1ServiceSyncList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSyncListRequest` | `src/TwilioSdk/Requests/SyncV1SyncList/CreateSyncListRequest.cs` |
| `SyncV1ServiceSyncList` | `src/TwilioSdk/Models/SyncV1ServiceSyncList.cs` |

### DeleteSyncList

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSyncList(DeleteSyncListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSyncListRequest` | `src/TwilioSdk/Requests/SyncV1SyncList/DeleteSyncListRequest.cs` |

### FetchSyncList

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSyncList(FetchSyncListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceSyncList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSyncListRequest` | `src/TwilioSdk/Requests/SyncV1SyncList/FetchSyncListRequest.cs` |
| `SyncV1ServiceSyncList` | `src/TwilioSdk/Models/SyncV1ServiceSyncList.cs` |

### ListSyncList

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSyncList(ListSyncListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSyncListResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSyncListRequest` | `src/TwilioSdk/Requests/SyncV1SyncList/ListSyncListRequest.cs` |
| `ListSyncListResponse` | `src/TwilioSdk/Models/ListSyncListResponse.cs` |

### UpdateSyncList

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSyncList(UpdateSyncListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceSyncList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSyncListRequest` | `src/TwilioSdk/Requests/SyncV1SyncList/UpdateSyncListRequest.cs` |
| `SyncV1ServiceSyncList` | `src/TwilioSdk/Models/SyncV1ServiceSyncList.cs` |


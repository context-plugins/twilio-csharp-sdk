<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1SyncListPermission — operations

Accessor: `client.SyncV1SyncListPermission` · Source: `src/TwilioSdk/Api/SyncV1SyncListPermission.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSyncListPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSyncListPermission(DeleteSyncListPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`, `Identity`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSyncListPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncListPermission/DeleteSyncListPermissionRequest.cs` |

### FetchSyncListPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSyncListPermission(FetchSyncListPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`, `Identity`
- **Returns**: `SyncV1ServiceSyncListSyncListPermission`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSyncListPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncListPermission/FetchSyncListPermissionRequest.cs` |
| `SyncV1ServiceSyncListSyncListPermission` | `src/TwilioSdk/Models/SyncV1ServiceSyncListSyncListPermission.cs` |

### ListSyncListPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSyncListPermission(ListSyncListPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSyncListPermissionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSyncListPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncListPermission/ListSyncListPermissionRequest.cs` |
| `ListSyncListPermissionResponse` | `src/TwilioSdk/Models/ListSyncListPermissionResponse.cs` |

### UpdateSyncListPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSyncListPermission(UpdateSyncListPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`, `Identity`, `Read`, `Write`, `Manage`
- **Returns**: `SyncV1ServiceSyncListSyncListPermission`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSyncListPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncListPermission/UpdateSyncListPermissionRequest.cs` |
| `SyncV1ServiceSyncListSyncListPermission` | `src/TwilioSdk/Models/SyncV1ServiceSyncListSyncListPermission.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1SyncMapPermission — operations

Accessor: `client.SyncV1SyncMapPermission` · Source: `src/TwilioSdk/Api/SyncV1SyncMapPermission.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSyncMapPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSyncMapPermission(DeleteSyncMapPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`, `Identity`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSyncMapPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapPermission/DeleteSyncMapPermissionRequest.cs` |

### FetchSyncMapPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSyncMapPermission(FetchSyncMapPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`, `Identity`
- **Returns**: `SyncV1ServiceSyncMapSyncMapPermission`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSyncMapPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapPermission/FetchSyncMapPermissionRequest.cs` |
| `SyncV1ServiceSyncMapSyncMapPermission` | `src/TwilioSdk/Models/SyncV1ServiceSyncMapSyncMapPermission.cs` |

### ListSyncMapPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSyncMapPermission(ListSyncMapPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSyncMapPermissionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSyncMapPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapPermission/ListSyncMapPermissionRequest.cs` |
| `ListSyncMapPermissionResponse` | `src/TwilioSdk/Models/ListSyncMapPermissionResponse.cs` |

### UpdateSyncMapPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSyncMapPermission(UpdateSyncMapPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`, `Identity`, `Read`, `Write`, `Manage`
- **Returns**: `SyncV1ServiceSyncMapSyncMapPermission`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSyncMapPermissionRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapPermission/UpdateSyncMapPermissionRequest.cs` |
| `SyncV1ServiceSyncMapSyncMapPermission` | `src/TwilioSdk/Models/SyncV1ServiceSyncMapSyncMapPermission.cs` |


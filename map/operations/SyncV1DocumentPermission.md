<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1DocumentPermission — operations

Accessor: `client.SyncV1DocumentPermission` · Source: `src/TwilioSdk/Api/SyncV1DocumentPermission.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDocumentPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteDocumentPermission(DeleteDocumentPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `DocumentSid`, `Identity`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDocumentPermissionRequest` | `src/TwilioSdk/Requests/SyncV1DocumentPermission/DeleteDocumentPermissionRequest.cs` |

### FetchDocumentPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDocumentPermission(FetchDocumentPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `DocumentSid`, `Identity`
- **Returns**: `SyncV1ServiceDocumentDocumentPermission`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDocumentPermissionRequest` | `src/TwilioSdk/Requests/SyncV1DocumentPermission/FetchDocumentPermissionRequest.cs` |
| `SyncV1ServiceDocumentDocumentPermission` | `src/TwilioSdk/Models/SyncV1ServiceDocumentDocumentPermission.cs` |

### ListDocumentPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListDocumentPermission(ListDocumentPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `DocumentSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListDocumentPermissionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListDocumentPermissionRequest` | `src/TwilioSdk/Requests/SyncV1DocumentPermission/ListDocumentPermissionRequest.cs` |
| `ListDocumentPermissionResponse` | `src/TwilioSdk/Models/ListDocumentPermissionResponse.cs` |

### UpdateDocumentPermission

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateDocumentPermission(UpdateDocumentPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `DocumentSid`, `Identity`, `Read`, `Write`, `Manage`
- **Returns**: `SyncV1ServiceDocumentDocumentPermission`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateDocumentPermissionRequest` | `src/TwilioSdk/Requests/SyncV1DocumentPermission/UpdateDocumentPermissionRequest.cs` |
| `SyncV1ServiceDocumentDocumentPermission` | `src/TwilioSdk/Models/SyncV1ServiceDocumentDocumentPermission.cs` |


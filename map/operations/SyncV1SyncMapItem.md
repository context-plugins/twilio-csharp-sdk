<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1SyncMapItem — operations

Accessor: `client.SyncV1SyncMapItem` · Source: `src/TwilioSdk/Api/SyncV1SyncMapItem.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSyncMapItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSyncMapItem(CreateSyncMapItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`, `Key`, `Data`
- **Returns**: `SyncV1ServiceSyncMapSyncMapItem`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSyncMapItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapItem/CreateSyncMapItemRequest.cs` |
| `SyncV1ServiceSyncMapSyncMapItem` | `src/TwilioSdk/Models/SyncV1ServiceSyncMapSyncMapItem.cs` |

### DeleteSyncMapItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSyncMapItem(DeleteSyncMapItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`, `Key`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSyncMapItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapItem/DeleteSyncMapItemRequest.cs` |

### FetchSyncMapItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSyncMapItem(FetchSyncMapItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`, `Key`
- **Returns**: `SyncV1ServiceSyncMapSyncMapItem`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSyncMapItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapItem/FetchSyncMapItemRequest.cs` |
| `SyncV1ServiceSyncMapSyncMapItem` | `src/TwilioSdk/Models/SyncV1ServiceSyncMapSyncMapItem.cs` |

### ListSyncMapItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSyncMapItem(ListSyncMapItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`
- **Query params (wire ← C#)**: `Order` ← `Order`, `From` ← `From`, `Bounds` ← `Bounds`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSyncMapItemResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSyncMapItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapItem/ListSyncMapItemRequest.cs` |
| `ChallengeEnumListOrders` | `src/TwilioSdk/Models/Enums/ChallengeEnumListOrders.cs` |
| `SyncMapItemEnumQueryFromBoundType` | `src/TwilioSdk/Models/Enums/SyncMapItemEnumQueryFromBoundType.cs` |
| `ListSyncMapItemResponse` | `src/TwilioSdk/Models/ListSyncMapItemResponse.cs` |

### UpdateSyncMapItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSyncMapItem(UpdateSyncMapItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `MapSid`, `Key`
- **Returns**: `SyncV1ServiceSyncMapSyncMapItem`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSyncMapItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncMapItem/UpdateSyncMapItemRequest.cs` |
| `SyncV1ServiceSyncMapSyncMapItem` | `src/TwilioSdk/Models/SyncV1ServiceSyncMapSyncMapItem.cs` |


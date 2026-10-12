<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1SyncListItem — operations

Accessor: `client.SyncV1SyncListItem` · Source: `src/TwilioSdk/Api/SyncV1SyncListItem.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSyncListItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSyncListItem(CreateSyncListItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`, `Data`
- **Returns**: `SyncV1ServiceSyncListSyncListItem`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSyncListItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncListItem/CreateSyncListItemRequest.cs` |
| `SyncV1ServiceSyncListSyncListItem` | `src/TwilioSdk/Models/SyncV1ServiceSyncListSyncListItem.cs` |

### DeleteSyncListItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSyncListItem(DeleteSyncListItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`, `Index`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSyncListItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncListItem/DeleteSyncListItemRequest.cs` |

### FetchSyncListItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSyncListItem(FetchSyncListItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`, `Index`
- **Returns**: `SyncV1ServiceSyncListSyncListItem`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSyncListItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncListItem/FetchSyncListItemRequest.cs` |
| `SyncV1ServiceSyncListSyncListItem` | `src/TwilioSdk/Models/SyncV1ServiceSyncListSyncListItem.cs` |

### ListSyncListItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSyncListItem(ListSyncListItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`
- **Query params (wire ← C#)**: `Order` ← `Order`, `From` ← `From`, `Bounds` ← `Bounds`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSyncListItemResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSyncListItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncListItem/ListSyncListItemRequest.cs` |
| `ChallengeEnumListOrders` | `src/TwilioSdk/Models/Enums/ChallengeEnumListOrders.cs` |
| `SyncListItemEnumQueryFromBoundType` | `src/TwilioSdk/Models/Enums/SyncListItemEnumQueryFromBoundType.cs` |
| `ListSyncListItemResponse` | `src/TwilioSdk/Models/ListSyncListItemResponse.cs` |

### UpdateSyncListItem

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSyncListItem(UpdateSyncListItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ListSid`, `Index`
- **Returns**: `SyncV1ServiceSyncListSyncListItem`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSyncListItemRequest` | `src/TwilioSdk/Requests/SyncV1SyncListItem/UpdateSyncListItemRequest.cs` |
| `SyncV1ServiceSyncListSyncListItem` | `src/TwilioSdk/Models/SyncV1ServiceSyncListSyncListItem.cs` |


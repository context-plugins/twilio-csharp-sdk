<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1ServiceApi — operations

Accessor: `client.SyncV1ServiceApi` · Source: `src/TwilioSdk/Api/SyncV1ServiceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService5

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateService5(CreateService5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SyncV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateService5Request` | `src/TwilioSdk/Requests/SyncV1ServiceApi/CreateService5Request.cs` |
| `SyncV1Service` | `src/TwilioSdk/Models/SyncV1Service.cs` |

### DeleteService5

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteService5(DeleteService5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteService5Request` | `src/TwilioSdk/Requests/SyncV1ServiceApi/DeleteService5Request.cs` |

### FetchService5

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchService5(FetchService5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `SyncV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchService5Request` | `src/TwilioSdk/Requests/SyncV1ServiceApi/FetchService5Request.cs` |
| `SyncV1Service` | `src/TwilioSdk/Models/SyncV1Service.cs` |

### ListService5

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListService5(ListService5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceResponse4`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListService5Request` | `src/TwilioSdk/Requests/SyncV1ServiceApi/ListService5Request.cs` |
| `ListServiceResponse4` | `src/TwilioSdk/Models/ListServiceResponse4.cs` |

### UpdateService4

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateService4(UpdateService4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `SyncV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateService4Request` | `src/TwilioSdk/Requests/SyncV1ServiceApi/UpdateService4Request.cs` |
| `SyncV1Service` | `src/TwilioSdk/Models/SyncV1Service.cs` |


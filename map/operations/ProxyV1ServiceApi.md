<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProxyV1ServiceApi — operations

Accessor: `client.ProxyV1ServiceApi` · Source: `src/TwilioSdk/Api/ProxyV1ServiceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService4

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateService4(CreateService4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UniqueName`
- **Returns**: `ProxyV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateService4Request` | `src/TwilioSdk/Requests/ProxyV1ServiceApi/CreateService4Request.cs` |
| `ServiceEnumGeoMatchLevel` | `src/TwilioSdk/Models/Enums/ServiceEnumGeoMatchLevel.cs` |
| `ServiceEnumNumberSelectionBehavior` | `src/TwilioSdk/Models/Enums/ServiceEnumNumberSelectionBehavior.cs` |
| `ProxyV1Service` | `src/TwilioSdk/Models/ProxyV1Service.cs` |

### DeleteService4

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteService4(DeleteService4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteService4Request` | `src/TwilioSdk/Requests/ProxyV1ServiceApi/DeleteService4Request.cs` |

### FetchService4

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchService4(FetchService4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ProxyV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchService4Request` | `src/TwilioSdk/Requests/ProxyV1ServiceApi/FetchService4Request.cs` |
| `ProxyV1Service` | `src/TwilioSdk/Models/ProxyV1Service.cs` |

### ListService4

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListService4(ListService4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceResponse3`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListService4Request` | `src/TwilioSdk/Requests/ProxyV1ServiceApi/ListService4Request.cs` |
| `ListServiceResponse3` | `src/TwilioSdk/Models/ListServiceResponse3.cs` |

### UpdateService3

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateService3(UpdateService3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ProxyV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateService3Request` | `src/TwilioSdk/Requests/ProxyV1ServiceApi/UpdateService3Request.cs` |
| `ServiceEnumGeoMatchLevel` | `src/TwilioSdk/Models/Enums/ServiceEnumGeoMatchLevel.cs` |
| `ServiceEnumNumberSelectionBehavior` | `src/TwilioSdk/Models/Enums/ServiceEnumNumberSelectionBehavior.cs` |
| `ProxyV1Service` | `src/TwilioSdk/Models/ProxyV1Service.cs` |


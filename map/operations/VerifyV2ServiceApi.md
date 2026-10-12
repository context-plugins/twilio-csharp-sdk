<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2ServiceApi — operations

Accessor: `client.VerifyV2ServiceApi` · Source: `src/TwilioSdk/Api/VerifyV2ServiceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService2

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateService2(CreateService2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`
- **Returns**: `VerifyV2Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateService2Request` | `src/TwilioSdk/Requests/VerifyV2ServiceApi/CreateService2Request.cs` |
| `VerifyV2Service` | `src/TwilioSdk/Models/VerifyV2Service.cs` |

### DeleteService2

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteService2(DeleteService2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteService2Request` | `src/TwilioSdk/Requests/VerifyV2ServiceApi/DeleteService2Request.cs` |

### FetchService2

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchService2(FetchService2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `VerifyV2Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchService2Request` | `src/TwilioSdk/Requests/VerifyV2ServiceApi/FetchService2Request.cs` |
| `VerifyV2Service` | `src/TwilioSdk/Models/VerifyV2Service.cs` |

### ListService2

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListService2(ListService2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListService2Request` | `src/TwilioSdk/Requests/VerifyV2ServiceApi/ListService2Request.cs` |
| `ListServiceResponse1` | `src/TwilioSdk/Models/ListServiceResponse1.cs` |

### UpdateService2

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateService2(UpdateService2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `VerifyV2Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateService2Request` | `src/TwilioSdk/Requests/VerifyV2ServiceApi/UpdateService2Request.cs` |
| `VerifyV2Service` | `src/TwilioSdk/Models/VerifyV2Service.cs` |


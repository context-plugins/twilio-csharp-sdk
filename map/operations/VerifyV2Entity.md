<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Entity — operations

Accessor: `client.VerifyV2Entity` · Source: `src/TwilioSdk/Api/VerifyV2Entity.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEntity

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateEntity(CreateEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`
- **Returns**: `VerifyV2ServiceEntity`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateEntityRequest` | `src/TwilioSdk/Requests/VerifyV2Entity/CreateEntityRequest.cs` |
| `VerifyV2ServiceEntity` | `src/TwilioSdk/Models/VerifyV2ServiceEntity.cs` |

### DeleteEntity

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteEntity(DeleteEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteEntityRequest` | `src/TwilioSdk/Requests/VerifyV2Entity/DeleteEntityRequest.cs` |

### FetchEntity

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEntity(FetchEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`
- **Returns**: `VerifyV2ServiceEntity`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEntityRequest` | `src/TwilioSdk/Requests/VerifyV2Entity/FetchEntityRequest.cs` |
| `VerifyV2ServiceEntity` | `src/TwilioSdk/Models/VerifyV2ServiceEntity.cs` |

### ListEntity

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEntity(ListEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEntityResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEntityRequest` | `src/TwilioSdk/Requests/VerifyV2Entity/ListEntityRequest.cs` |
| `ListEntityResponse` | `src/TwilioSdk/Models/ListEntityResponse.cs` |


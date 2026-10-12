<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1TrustProducts — operations

Accessor: `client.TrusthubV1TrustProducts` · Source: `src/TwilioSdk/Api/TrusthubV1TrustProducts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrustProduct

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTrustProduct(CreateTrustProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Email`, `PolicySid`
- **Returns**: `TrusthubV1TrustProduct`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrustProductRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProducts/CreateTrustProductRequest.cs` |
| `TrusthubV1TrustProduct` | `src/TwilioSdk/Models/TrusthubV1TrustProduct.cs` |

### DeleteTrustProduct

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTrustProduct(DeleteTrustProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTrustProductRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProducts/DeleteTrustProductRequest.cs` |

### FetchTrustProduct

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTrustProduct(FetchTrustProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1TrustProduct`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTrustProductRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProducts/FetchTrustProductRequest.cs` |
| `TrusthubV1TrustProduct` | `src/TwilioSdk/Models/TrusthubV1TrustProduct.cs` |

### ListTrustProduct

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTrustProduct(ListTrustProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `FriendlyName` ← `FriendlyName`, `PolicySid` ← `PolicySid`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTrustProductResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTrustProductRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProducts/ListTrustProductRequest.cs` |
| `TrustProductEnumStatus` | `src/TwilioSdk/Models/Enums/TrustProductEnumStatus.cs` |
| `ListTrustProductResponse` | `src/TwilioSdk/Models/ListTrustProductResponse.cs` |

### UpdateTrustProduct

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateTrustProduct(UpdateTrustProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1TrustProduct`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTrustProductRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProducts/UpdateTrustProductRequest.cs` |
| `TrustProductEnumStatus` | `src/TwilioSdk/Models/Enums/TrustProductEnumStatus.cs` |
| `TrusthubV1TrustProduct` | `src/TwilioSdk/Models/TrusthubV1TrustProduct.cs` |


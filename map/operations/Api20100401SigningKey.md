<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401SigningKey — operations

Accessor: `client.Api20100401SigningKey` · Source: `src/TwilioSdk/Api/Api20100401SigningKey.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSigningKey

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSigningKey(DeleteSigningKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSigningKeyRequest` | `src/TwilioSdk/Requests/Api20100401SigningKey/DeleteSigningKeyRequest.cs` |

### FetchSigningKey

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSigningKey(FetchSigningKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountSigningKey`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSigningKeyRequest` | `src/TwilioSdk/Requests/Api20100401SigningKey/FetchSigningKeyRequest.cs` |
| `ApiV2010AccountSigningKey` | `src/TwilioSdk/Models/ApiV2010AccountSigningKey.cs` |

### ListSigningKey

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSigningKey(ListSigningKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSigningKeyResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSigningKeyRequest` | `src/TwilioSdk/Requests/Api20100401SigningKey/ListSigningKeyRequest.cs` |
| `ListSigningKeyResponse` | `src/TwilioSdk/Models/ListSigningKeyResponse.cs` |

### UpdateSigningKey

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSigningKey(UpdateSigningKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountSigningKey`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSigningKeyRequest` | `src/TwilioSdk/Requests/Api20100401SigningKey/UpdateSigningKeyRequest.cs` |
| `ApiV2010AccountSigningKey` | `src/TwilioSdk/Models/ApiV2010AccountSigningKey.cs` |


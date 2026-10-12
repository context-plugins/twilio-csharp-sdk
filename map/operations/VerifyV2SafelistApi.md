<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2SafelistApi — operations

Accessor: `client.VerifyV2SafelistApi` · Source: `src/TwilioSdk/Api/VerifyV2SafelistApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSafelist

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSafelist(CreateSafelistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`
- **Returns**: `VerifyV2Safelist`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSafelistRequest` | `src/TwilioSdk/Requests/VerifyV2SafelistApi/CreateSafelistRequest.cs` |
| `VerifyV2Safelist` | `src/TwilioSdk/Models/VerifyV2Safelist.cs` |

### DeleteSafelist

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSafelist(DeleteSafelistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSafelistRequest` | `src/TwilioSdk/Requests/VerifyV2SafelistApi/DeleteSafelistRequest.cs` |

### FetchSafelist

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSafelist(FetchSafelistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`
- **Returns**: `VerifyV2Safelist`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSafelistRequest` | `src/TwilioSdk/Requests/VerifyV2SafelistApi/FetchSafelistRequest.cs` |
| `VerifyV2Safelist` | `src/TwilioSdk/Models/VerifyV2Safelist.cs` |


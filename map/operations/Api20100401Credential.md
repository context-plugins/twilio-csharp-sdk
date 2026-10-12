<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Credential — operations

Accessor: `client.Api20100401Credential` · Source: `src/TwilioSdk/Api/Api20100401Credential.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipCredential

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipCredential(CreateSipCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CredentialListSid`, `Username`, `Password`
- **Returns**: `ApiV2010AccountSipSipCredentialListSipCredential`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipCredentialRequest` | `src/TwilioSdk/Requests/Api20100401Credential/CreateSipCredentialRequest.cs` |
| `ApiV2010AccountSipSipCredentialListSipCredential` | `src/TwilioSdk/Models/ApiV2010AccountSipSipCredentialListSipCredential.cs` |

### DeleteSipCredential

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipCredential(DeleteSipCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CredentialListSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipCredentialRequest` | `src/TwilioSdk/Requests/Api20100401Credential/DeleteSipCredentialRequest.cs` |

### FetchSipCredential

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipCredential(FetchSipCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CredentialListSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipCredentialListSipCredential`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipCredentialRequest` | `src/TwilioSdk/Requests/Api20100401Credential/FetchSipCredentialRequest.cs` |
| `ApiV2010AccountSipSipCredentialListSipCredential` | `src/TwilioSdk/Models/ApiV2010AccountSipSipCredentialListSipCredential.cs` |

### ListSipCredential

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipCredential(ListSipCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CredentialListSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipCredentialResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipCredentialRequest` | `src/TwilioSdk/Requests/Api20100401Credential/ListSipCredentialRequest.cs` |
| `ListSipCredentialResponse` | `src/TwilioSdk/Models/ListSipCredentialResponse.cs` |

### UpdateSipCredential

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSipCredential(UpdateSipCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CredentialListSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipCredentialListSipCredential`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSipCredentialRequest` | `src/TwilioSdk/Requests/Api20100401Credential/UpdateSipCredentialRequest.cs` |
| `ApiV2010AccountSipSipCredentialListSipCredential` | `src/TwilioSdk/Models/ApiV2010AccountSipSipCredentialListSipCredential.cs` |


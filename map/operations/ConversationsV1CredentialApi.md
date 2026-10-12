<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1CredentialApi — operations

Accessor: `client.ConversationsV1CredentialApi` · Source: `src/TwilioSdk/Api/ConversationsV1CredentialApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCredential

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCredential(CreateCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Type`
- **Returns**: `ConversationsV1Credential`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCredentialRequest` | `src/TwilioSdk/Requests/ConversationsV1CredentialApi/CreateCredentialRequest.cs` |
| `CredentialEnumPushType` | `src/TwilioSdk/Models/Enums/CredentialEnumPushType.cs` |
| `ConversationsV1Credential` | `src/TwilioSdk/Models/ConversationsV1Credential.cs` |

### DeleteCredential

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteCredential(DeleteCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCredentialRequest` | `src/TwilioSdk/Requests/ConversationsV1CredentialApi/DeleteCredentialRequest.cs` |

### FetchCredential

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCredential(FetchCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1Credential`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCredentialRequest` | `src/TwilioSdk/Requests/ConversationsV1CredentialApi/FetchCredentialRequest.cs` |
| `ConversationsV1Credential` | `src/TwilioSdk/Models/ConversationsV1Credential.cs` |

### ListCredential

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCredential(ListCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCredentialResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCredentialRequest` | `src/TwilioSdk/Requests/ConversationsV1CredentialApi/ListCredentialRequest.cs` |
| `ListCredentialResponse` | `src/TwilioSdk/Models/ListCredentialResponse.cs` |

### UpdateCredential

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateCredential(UpdateCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1Credential`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateCredentialRequest` | `src/TwilioSdk/Requests/ConversationsV1CredentialApi/UpdateCredentialRequest.cs` |
| `CredentialEnumPushType` | `src/TwilioSdk/Models/Enums/CredentialEnumPushType.cs` |
| `ConversationsV1Credential` | `src/TwilioSdk/Models/ConversationsV1Credential.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2AuthorizationDocumentApi — operations

Accessor: `client.NumbersV2AuthorizationDocumentApi` · Source: `src/TwilioSdk/Api/NumbersV2AuthorizationDocumentApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAuthorizationDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateAuthorizationDocument(CreateAuthorizationDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AddressSid`, `Email`, `ContactPhoneNumber`, `HostedNumberOrderSids`
- **Returns**: `NumbersV2AuthorizationDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAuthorizationDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2AuthorizationDocumentApi/CreateAuthorizationDocumentRequest.cs` |
| `NumbersV2AuthorizationDocument` | `src/TwilioSdk/Models/NumbersV2AuthorizationDocument.cs` |

### DeleteAuthorizationDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteAuthorizationDocument(DeleteAuthorizationDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAuthorizationDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2AuthorizationDocumentApi/DeleteAuthorizationDocumentRequest.cs` |

### FetchAuthorizationDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAuthorizationDocument(FetchAuthorizationDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2AuthorizationDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAuthorizationDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2AuthorizationDocumentApi/FetchAuthorizationDocumentRequest.cs` |
| `NumbersV2AuthorizationDocument` | `src/TwilioSdk/Models/NumbersV2AuthorizationDocument.cs` |

### ListAuthorizationDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAuthorizationDocument(ListAuthorizationDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Email` ← `Email`, `Status` ← `Status`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAuthorizationDocumentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAuthorizationDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2AuthorizationDocumentApi/ListAuthorizationDocumentRequest.cs` |
| `AuthorizationDocumentEnumStatus` | `src/TwilioSdk/Models/Enums/AuthorizationDocumentEnumStatus.cs` |
| `ListAuthorizationDocumentResponse` | `src/TwilioSdk/Models/ListAuthorizationDocumentResponse.cs` |


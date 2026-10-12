<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2SupportingDocument — operations

Accessor: `client.NumbersV2SupportingDocument` · Source: `src/TwilioSdk/Api/NumbersV2SupportingDocument.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSupportingDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSupportingDocument(CreateSupportingDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Type`
- **Returns**: `NumbersV2RegulatoryComplianceSupportingDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSupportingDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2SupportingDocument/CreateSupportingDocumentRequest.cs` |
| `NumbersV2RegulatoryComplianceSupportingDocument` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceSupportingDocument.cs` |

### DeleteSupportingDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSupportingDocument(DeleteSupportingDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSupportingDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2SupportingDocument/DeleteSupportingDocumentRequest.cs` |

### FetchSupportingDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSupportingDocument(FetchSupportingDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceSupportingDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSupportingDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2SupportingDocument/FetchSupportingDocumentRequest.cs` |
| `NumbersV2RegulatoryComplianceSupportingDocument` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceSupportingDocument.cs` |

### ListSupportingDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSupportingDocument(ListSupportingDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSupportingDocumentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSupportingDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2SupportingDocument/ListSupportingDocumentRequest.cs` |
| `ListSupportingDocumentResponse` | `src/TwilioSdk/Models/ListSupportingDocumentResponse.cs` |

### UpdateSupportingDocument

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSupportingDocument(UpdateSupportingDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceSupportingDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSupportingDocumentRequest` | `src/TwilioSdk/Requests/NumbersV2SupportingDocument/UpdateSupportingDocumentRequest.cs` |
| `NumbersV2RegulatoryComplianceSupportingDocument` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceSupportingDocument.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1SupportingDocumentApi — operations

Accessor: `client.TrusthubV1SupportingDocumentApi` · Source: `src/TwilioSdk/Api/TrusthubV1SupportingDocumentApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSupportingDocument2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSupportingDocument2(CreateSupportingDocument2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Type`
- **Returns**: `TrusthubV1SupportingDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSupportingDocument2Request` | `src/TwilioSdk/Requests/TrusthubV1SupportingDocumentApi/CreateSupportingDocument2Request.cs` |
| `TrusthubV1SupportingDocument` | `src/TwilioSdk/Models/TrusthubV1SupportingDocument.cs` |

### DeleteSupportingDocument2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSupportingDocument2(DeleteSupportingDocument2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSupportingDocument2Request` | `src/TwilioSdk/Requests/TrusthubV1SupportingDocumentApi/DeleteSupportingDocument2Request.cs` |

### FetchSupportingDocument2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSupportingDocument2(FetchSupportingDocument2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1SupportingDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSupportingDocument2Request` | `src/TwilioSdk/Requests/TrusthubV1SupportingDocumentApi/FetchSupportingDocument2Request.cs` |
| `TrusthubV1SupportingDocument` | `src/TwilioSdk/Models/TrusthubV1SupportingDocument.cs` |

### ListSupportingDocument2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSupportingDocument2(ListSupportingDocument2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSupportingDocumentResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSupportingDocument2Request` | `src/TwilioSdk/Requests/TrusthubV1SupportingDocumentApi/ListSupportingDocument2Request.cs` |
| `ListSupportingDocumentResponse1` | `src/TwilioSdk/Models/ListSupportingDocumentResponse1.cs` |

### UpdateSupportingDocument2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSupportingDocument2(UpdateSupportingDocument2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1SupportingDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSupportingDocument2Request` | `src/TwilioSdk/Requests/TrusthubV1SupportingDocumentApi/UpdateSupportingDocument2Request.cs` |
| `TrusthubV1SupportingDocument` | `src/TwilioSdk/Models/TrusthubV1SupportingDocument.cs` |


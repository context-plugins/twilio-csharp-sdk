<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncV1Document — operations

Accessor: `client.SyncV1Document` · Source: `src/TwilioSdk/Api/SyncV1Document.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDocument

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateDocument(CreateDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Returns**: `SyncV1ServiceDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDocumentRequest` | `src/TwilioSdk/Requests/SyncV1Document/CreateDocumentRequest.cs` |
| `SyncV1ServiceDocument` | `src/TwilioSdk/Models/SyncV1ServiceDocument.cs` |

### DeleteDocument

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteDocument(DeleteDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDocumentRequest` | `src/TwilioSdk/Requests/SyncV1Document/DeleteDocumentRequest.cs` |

### FetchDocument

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDocument(FetchDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDocumentRequest` | `src/TwilioSdk/Requests/SyncV1Document/FetchDocumentRequest.cs` |
| `SyncV1ServiceDocument` | `src/TwilioSdk/Models/SyncV1ServiceDocument.cs` |

### ListDocument

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListDocument(ListDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListDocumentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListDocumentRequest` | `src/TwilioSdk/Requests/SyncV1Document/ListDocumentRequest.cs` |
| `ListDocumentResponse` | `src/TwilioSdk/Models/ListDocumentResponse.cs` |

### UpdateDocument

- **Server group**: `Default12`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateDocument(UpdateDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `SyncV1ServiceDocument`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateDocumentRequest` | `src/TwilioSdk/Requests/SyncV1Document/UpdateDocumentRequest.cs` |
| `SyncV1ServiceDocument` | `src/TwilioSdk/Models/SyncV1ServiceDocument.cs` |


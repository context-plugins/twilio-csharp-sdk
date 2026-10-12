<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contentv1ContentApi — operations

Accessor: `client.Contentv1ContentApi` · Source: `src/TwilioSdk/Api/Contentv1ContentApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContent

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateContent(CreateContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ContentV1Content`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateContentRequest` | `src/TwilioSdk/Requests/Contentv1ContentApi/CreateContentRequest.cs` |
| `ContentCreateRequest` | `src/TwilioSdk/Models/ContentCreateRequest.cs` |
| `ContentV1Content` | `src/TwilioSdk/Models/ContentV1Content.cs` |

### DeleteContent

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteContent(DeleteContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteContentRequest` | `src/TwilioSdk/Requests/Contentv1ContentApi/DeleteContentRequest.cs` |

### FetchContent

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchContent(FetchContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ContentV1Content`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchContentRequest` | `src/TwilioSdk/Requests/Contentv1ContentApi/FetchContentRequest.cs` |
| `ContentV1Content` | `src/TwilioSdk/Models/ContentV1Content.cs` |

### ListContent

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListContent(ListContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListContentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListContentRequest` | `src/TwilioSdk/Requests/Contentv1ContentApi/ListContentRequest.cs` |
| `ListContentResponse` | `src/TwilioSdk/Models/ListContentResponse.cs` |

### UpdateContent

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateContent(UpdateContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `Body`
- **Returns**: `ContentV1Content`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateContentRequest` | `src/TwilioSdk/Requests/Contentv1ContentApi/UpdateContentRequest.cs` |
| `ContentUpdateRequest` | `src/TwilioSdk/Models/ContentUpdateRequest.cs` |
| `ContentV1Content` | `src/TwilioSdk/Models/ContentV1Content.cs` |


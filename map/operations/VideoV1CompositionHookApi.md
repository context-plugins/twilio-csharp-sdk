<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1CompositionHookApi — operations

Accessor: `client.VideoV1CompositionHookApi` · Source: `src/TwilioSdk/Api/VideoV1CompositionHookApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCompositionHook

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCompositionHook(CreateCompositionHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`
- **Returns**: `VideoV1CompositionHook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCompositionHookRequest` | `src/TwilioSdk/Requests/VideoV1CompositionHookApi/CreateCompositionHookRequest.cs` |
| `CompositionHookEnumFormat` | `src/TwilioSdk/Models/Enums/CompositionHookEnumFormat.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `VideoV1CompositionHook` | `src/TwilioSdk/Models/VideoV1CompositionHook.cs` |

### DeleteCompositionHook

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteCompositionHook(DeleteCompositionHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCompositionHookRequest` | `src/TwilioSdk/Requests/VideoV1CompositionHookApi/DeleteCompositionHookRequest.cs` |

### FetchCompositionHook

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCompositionHook(FetchCompositionHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `VideoV1CompositionHook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCompositionHookRequest` | `src/TwilioSdk/Requests/VideoV1CompositionHookApi/FetchCompositionHookRequest.cs` |
| `VideoV1CompositionHook` | `src/TwilioSdk/Models/VideoV1CompositionHook.cs` |

### ListCompositionHook

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCompositionHook(ListCompositionHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Enabled` ← `Enabled`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCompositionHookResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCompositionHookRequest` | `src/TwilioSdk/Requests/VideoV1CompositionHookApi/ListCompositionHookRequest.cs` |
| `ListCompositionHookResponse` | `src/TwilioSdk/Models/ListCompositionHookResponse.cs` |

### UpdateCompositionHook

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateCompositionHook(UpdateCompositionHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `FriendlyName`
- **Returns**: `VideoV1CompositionHook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateCompositionHookRequest` | `src/TwilioSdk/Requests/VideoV1CompositionHookApi/UpdateCompositionHookRequest.cs` |
| `CompositionHookEnumFormat` | `src/TwilioSdk/Models/Enums/CompositionHookEnumFormat.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `VideoV1CompositionHook` | `src/TwilioSdk/Models/VideoV1CompositionHook.cs` |


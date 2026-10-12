<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1CompositionApi — operations

Accessor: `client.VideoV1CompositionApi` · Source: `src/TwilioSdk/Api/VideoV1CompositionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComposition

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateComposition(CreateCompositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Returns**: `VideoV1Composition`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCompositionRequest` | `src/TwilioSdk/Requests/VideoV1CompositionApi/CreateCompositionRequest.cs` |
| `CompositionEnumFormat` | `src/TwilioSdk/Models/Enums/CompositionEnumFormat.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `VideoV1Composition` | `src/TwilioSdk/Models/VideoV1Composition.cs` |

### DeleteComposition

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteComposition(DeleteCompositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCompositionRequest` | `src/TwilioSdk/Requests/VideoV1CompositionApi/DeleteCompositionRequest.cs` |

### FetchComposition

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchComposition(FetchCompositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `VideoV1Composition`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCompositionRequest` | `src/TwilioSdk/Requests/VideoV1CompositionApi/FetchCompositionRequest.cs` |
| `VideoV1Composition` | `src/TwilioSdk/Models/VideoV1Composition.cs` |

### ListComposition

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListComposition(ListCompositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `RoomSid` ← `RoomSid`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCompositionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCompositionRequest` | `src/TwilioSdk/Requests/VideoV1CompositionApi/ListCompositionRequest.cs` |
| `CompositionEnumStatus` | `src/TwilioSdk/Models/Enums/CompositionEnumStatus.cs` |
| `ListCompositionResponse` | `src/TwilioSdk/Models/ListCompositionResponse.cs` |


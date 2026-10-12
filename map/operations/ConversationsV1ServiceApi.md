<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1ServiceApi — operations

Accessor: `client.ConversationsV1ServiceApi` · Source: `src/TwilioSdk/Api/ConversationsV1ServiceApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService3

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateService3(CreateService3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`
- **Returns**: `ConversationsV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateService3Request` | `src/TwilioSdk/Requests/ConversationsV1ServiceApi/CreateService3Request.cs` |
| `ConversationsV1Service` | `src/TwilioSdk/Models/ConversationsV1Service.cs` |

### DeleteService3

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteService3(DeleteService3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteService3Request` | `src/TwilioSdk/Requests/ConversationsV1ServiceApi/DeleteService3Request.cs` |

### FetchService3

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchService3(FetchService3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchService3Request` | `src/TwilioSdk/Requests/ConversationsV1ServiceApi/FetchService3Request.cs` |
| `ConversationsV1Service` | `src/TwilioSdk/Models/ConversationsV1Service.cs` |

### ListService3

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListService3(ListService3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceResponse2`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListService3Request` | `src/TwilioSdk/Requests/ConversationsV1ServiceApi/ListService3Request.cs` |
| `ListServiceResponse2` | `src/TwilioSdk/Models/ListServiceResponse2.cs` |


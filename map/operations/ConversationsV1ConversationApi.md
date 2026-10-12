<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1ConversationApi — operations

Accessor: `client.ConversationsV1ConversationApi` · Source: `src/TwilioSdk/Api/ConversationsV1ConversationApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConversation(CreateConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV1Conversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/CreateConversationRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationEnumState` | `src/TwilioSdk/Models/Enums/ConversationEnumState.cs` |
| `ConversationsV1Conversation` | `src/TwilioSdk/Models/ConversationsV1Conversation.cs` |

### CreateServiceConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateServiceConversation(CreateServiceConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/CreateServiceConversationRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ServiceConversationEnumState` | `src/TwilioSdk/Models/Enums/ServiceConversationEnumState.cs` |
| `ConversationsV1ServiceServiceConversation` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversation.cs` |

### DeleteConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConversation(DeleteConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/DeleteConversationRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### DeleteServiceConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceConversation(DeleteServiceConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/DeleteServiceConversationRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### FetchConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConversation(FetchConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1Conversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/FetchConversationRequest.cs` |
| `ConversationsV1Conversation` | `src/TwilioSdk/Models/ConversationsV1Conversation.cs` |

### FetchServiceConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceConversation(FetchServiceConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/FetchServiceConversationRequest.cs` |
| `ConversationsV1ServiceServiceConversation` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversation.cs` |

### ListConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConversation(ListConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `State` ← `State`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConversationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/ListConversationRequest.cs` |
| `ConversationEnumState` | `src/TwilioSdk/Models/Enums/ConversationEnumState.cs` |
| `ListConversationResponse` | `src/TwilioSdk/Models/ListConversationResponse.cs` |

### ListServiceConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceConversation(ListServiceConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Query params (wire ← C#)**: `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `State` ← `State`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceConversationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/ListServiceConversationRequest.cs` |
| `ServiceConversationEnumState` | `src/TwilioSdk/Models/Enums/ServiceConversationEnumState.cs` |
| `ListServiceConversationResponse` | `src/TwilioSdk/Models/ListServiceConversationResponse.cs` |

### UpdateConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConversation(UpdateConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1Conversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/UpdateConversationRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationEnumState` | `src/TwilioSdk/Models/Enums/ConversationEnumState.cs` |
| `ConversationsV1Conversation` | `src/TwilioSdk/Models/ConversationsV1Conversation.cs` |

### UpdateServiceConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceConversation(UpdateServiceConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationApi/UpdateServiceConversationRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ServiceConversationEnumState` | `src/TwilioSdk/Models/Enums/ServiceConversationEnumState.cs` |
| `ConversationsV1ServiceServiceConversation` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversation.cs` |


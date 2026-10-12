<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1UserConversation — operations

Accessor: `client.ConversationsV1UserConversation` · Source: `src/TwilioSdk/Api/ConversationsV1UserConversation.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteServiceUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceUserConversation(DeleteServiceUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `UserSid`, `ConversationSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/DeleteServiceUserConversationRequest.cs` |

### DeleteUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteUserConversation(DeleteUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserSid`, `ConversationSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/DeleteUserConversationRequest.cs` |

### FetchServiceUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceUserConversation(FetchServiceUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `UserSid`, `ConversationSid`
- **Returns**: `ConversationsV1ServiceServiceUserServiceUserConversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/FetchServiceUserConversationRequest.cs` |
| `ConversationsV1ServiceServiceUserServiceUserConversation` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceUserServiceUserConversation.cs` |

### FetchUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchUserConversation(FetchUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserSid`, `ConversationSid`
- **Returns**: `ConversationsV1UserUserConversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/FetchUserConversationRequest.cs` |
| `ConversationsV1UserUserConversation` | `src/TwilioSdk/Models/ConversationsV1UserUserConversation.cs` |

### ListServiceUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceUserConversation(ListServiceUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `UserSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceUserConversationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/ListServiceUserConversationRequest.cs` |
| `ListServiceUserConversationResponse` | `src/TwilioSdk/Models/ListServiceUserConversationResponse.cs` |

### ListUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUserConversation(ListUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUserConversationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/ListUserConversationRequest.cs` |
| `ListUserConversationResponse` | `src/TwilioSdk/Models/ListUserConversationResponse.cs` |

### UpdateServiceUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceUserConversation(UpdateServiceUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `UserSid`, `ConversationSid`
- **Returns**: `ConversationsV1ServiceServiceUserServiceUserConversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/UpdateServiceUserConversationRequest.cs` |
| `ServiceUserConversationEnumNotificationLevel` | `src/TwilioSdk/Models/Enums/ServiceUserConversationEnumNotificationLevel.cs` |
| `ConversationsV1ServiceServiceUserServiceUserConversation` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceUserServiceUserConversation.cs` |

### UpdateUserConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateUserConversation(UpdateUserConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserSid`, `ConversationSid`
- **Returns**: `ConversationsV1UserUserConversation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateUserConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1UserConversation/UpdateUserConversationRequest.cs` |
| `UserConversationEnumNotificationLevel` | `src/TwilioSdk/Models/Enums/UserConversationEnumNotificationLevel.cs` |
| `ConversationsV1UserUserConversation` | `src/TwilioSdk/Models/ConversationsV1UserUserConversation.cs` |


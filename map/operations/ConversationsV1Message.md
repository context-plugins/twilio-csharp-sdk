<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1Message — operations

Accessor: `client.ConversationsV1Message` · Source: `src/TwilioSdk/Api/ConversationsV1Message.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConversationMessage(CreateConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Returns**: `ConversationsV1ConversationConversationMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/CreateConversationMessageRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ConversationConversationMessage` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationMessage.cs` |

### CreateServiceConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateServiceConversationMessage(CreateServiceConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/CreateServiceConversationMessageRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationMessage` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationMessage.cs` |

### DeleteConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConversationMessage(DeleteConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/DeleteConversationMessageRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### DeleteServiceConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceConversationMessage(DeleteServiceConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/DeleteServiceConversationMessageRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### FetchConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConversationMessage(FetchConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ConversationConversationMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/FetchConversationMessageRequest.cs` |
| `ConversationsV1ConversationConversationMessage` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationMessage.cs` |

### FetchServiceConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceConversationMessage(FetchServiceConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/FetchServiceConversationMessageRequest.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationMessage` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationMessage.cs` |

### ListConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConversationMessage(ListConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Query params (wire ← C#)**: `Order` ← `Order`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConversationMessageResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/ListConversationMessageRequest.cs` |
| `ChallengeEnumListOrders` | `src/TwilioSdk/Models/Enums/ChallengeEnumListOrders.cs` |
| `ListConversationMessageResponse` | `src/TwilioSdk/Models/ListConversationMessageResponse.cs` |

### ListServiceConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceConversationMessage(ListServiceConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`
- **Query params (wire ← C#)**: `Order` ← `Order`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceConversationMessageResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/ListServiceConversationMessageRequest.cs` |
| `ChallengeEnumListOrders` | `src/TwilioSdk/Models/Enums/ChallengeEnumListOrders.cs` |
| `ListServiceConversationMessageResponse` | `src/TwilioSdk/Models/ListServiceConversationMessageResponse.cs` |

### UpdateConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConversationMessage(UpdateConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ConversationConversationMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/UpdateConversationMessageRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ConversationConversationMessage` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationMessage.cs` |

### UpdateServiceConversationMessage

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceConversationMessage(UpdateServiceConversationMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceConversationMessageRequest` | `src/TwilioSdk/Requests/ConversationsV1Message/UpdateServiceConversationMessageRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationMessage` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationMessage.cs` |


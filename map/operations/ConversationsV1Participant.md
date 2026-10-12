<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1Participant — operations

Accessor: `client.ConversationsV1Participant` · Source: `src/TwilioSdk/Api/ConversationsV1Participant.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConversationParticipant(CreateConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Returns**: `ConversationsV1ConversationConversationParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/CreateConversationParticipantRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ConversationConversationParticipant` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationParticipant.cs` |

### CreateServiceConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateServiceConversationParticipant(CreateServiceConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/CreateServiceConversationParticipantRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationParticipant` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationParticipant.cs` |

### DeleteConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConversationParticipant(DeleteConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/DeleteConversationParticipantRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### DeleteServiceConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceConversationParticipant(DeleteServiceConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/DeleteServiceConversationParticipantRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### FetchConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConversationParticipant(FetchConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ConversationConversationParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/FetchConversationParticipantRequest.cs` |
| `ConversationsV1ConversationConversationParticipant` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationParticipant.cs` |

### FetchServiceConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceConversationParticipant(FetchServiceConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/FetchServiceConversationParticipantRequest.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationParticipant` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationParticipant.cs` |

### ListConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConversationParticipant(ListConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConversationParticipantResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/ListConversationParticipantRequest.cs` |
| `ListConversationParticipantResponse` | `src/TwilioSdk/Models/ListConversationParticipantResponse.cs` |

### ListServiceConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceConversationParticipant(ListServiceConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceConversationParticipantResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/ListServiceConversationParticipantRequest.cs` |
| `ListServiceConversationParticipantResponse` | `src/TwilioSdk/Models/ListServiceConversationParticipantResponse.cs` |

### UpdateConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConversationParticipant(UpdateConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ConversationConversationParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/UpdateConversationParticipantRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ConversationConversationParticipant` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationParticipant.cs` |

### UpdateServiceConversationParticipant

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceConversationParticipant(UpdateServiceConversationParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceConversationParticipantRequest` | `src/TwilioSdk/Requests/ConversationsV1Participant/UpdateServiceConversationParticipantRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationParticipant` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationParticipant.cs` |


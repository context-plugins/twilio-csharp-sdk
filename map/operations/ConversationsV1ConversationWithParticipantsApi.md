<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1ConversationWithParticipantsApi — operations

Accessor: `client.ConversationsV1ConversationWithParticipantsApi` · Source: `src/TwilioSdk/Api/ConversationsV1ConversationWithParticipantsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConversationWithParticipants

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConversationWithParticipants(CreateConversationWithParticipantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV1ConversationWithParticipants`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateConversationWithParticipantsRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationWithParticipantsApi/CreateConversationWithParticipantsRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationWithParticipantsEnumState` | `src/TwilioSdk/Models/Enums/ConversationWithParticipantsEnumState.cs` |
| `ConversationsV1ConversationWithParticipants` | `src/TwilioSdk/Models/ConversationsV1ConversationWithParticipants.cs` |

### CreateServiceConversationWithParticipants

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateServiceConversationWithParticipants(CreateServiceConversationWithParticipantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConversationWithParticipants`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceConversationWithParticipantsRequest` | `src/TwilioSdk/Requests/ConversationsV1ConversationWithParticipantsApi/CreateServiceConversationWithParticipantsRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ServiceConversationWithParticipantsEnumState` | `src/TwilioSdk/Models/Enums/ServiceConversationWithParticipantsEnumState.cs` |
| `ConversationsV1ServiceServiceConversationWithParticipants` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationWithParticipants.cs` |


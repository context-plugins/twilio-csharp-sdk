<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1ParticipantConversationApi — operations

Accessor: `client.ConversationsV1ParticipantConversationApi` · Source: `src/TwilioSdk/Api/ConversationsV1ParticipantConversationApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListParticipantConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListParticipantConversation(ListParticipantConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Identity` ← `Identity`, `Address` ← `Address`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListParticipantConversationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListParticipantConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ParticipantConversationApi/ListParticipantConversationRequest.cs` |
| `ListParticipantConversationResponse` | `src/TwilioSdk/Models/ListParticipantConversationResponse.cs` |

### ListServiceParticipantConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceParticipantConversation(ListServiceParticipantConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Query params (wire ← C#)**: `Identity` ← `Identity`, `Address` ← `Address`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceParticipantConversationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceParticipantConversationRequest` | `src/TwilioSdk/Requests/ConversationsV1ParticipantConversationApi/ListServiceParticipantConversationRequest.cs` |
| `ListServiceParticipantConversationResponse` | `src/TwilioSdk/Models/ListServiceParticipantConversationResponse.cs` |


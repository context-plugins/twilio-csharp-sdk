<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV2ParticipantApi — operations

Accessor: `client.ConversationsV2ParticipantApi` · Source: `src/TwilioSdk/Api/ConversationsV2ParticipantApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateParticipantInConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateParticipantInConversation(CreateParticipantInConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Returns**: `ConversationsV2Participant`
- **Error**: `ApiException<CreateParticipantInConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 409, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateParticipantInConversationRequest` | `src/TwilioSdk/Requests/ConversationsV2ParticipantApi/CreateParticipantInConversationRequest.cs` |
| `V2ConversationsParticipantsRequest` | `src/TwilioSdk/Models/V2ConversationsParticipantsRequest.cs` |
| `ConversationsV2Participant` | `src/TwilioSdk/Models/ConversationsV2Participant.cs` |
| `CreateParticipantInConversationError` | `src/TwilioSdk/Errors/CreateParticipantInConversationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchParticipant2

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchParticipant2(FetchParticipant2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV2Participant`
- **Error**: `ApiException<FetchParticipant2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchParticipant2Request` | `src/TwilioSdk/Requests/ConversationsV2ParticipantApi/FetchParticipant2Request.cs` |
| `ConversationsV2Participant` | `src/TwilioSdk/Models/ConversationsV2Participant.cs` |
| `FetchParticipant2Error` | `src/TwilioSdk/Errors/FetchParticipant2Error.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### ListParticipantByConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListParticipantByConversation(ListParticipantByConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `pageToken` ← `PageToken`
- **Returns**: `V2ConversationsParticipantsResponse`
- **Error**: `ApiException<ListParticipantByConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListParticipantByConversationRequest` | `src/TwilioSdk/Requests/ConversationsV2ParticipantApi/ListParticipantByConversationRequest.cs` |
| `V2ConversationsParticipantsResponse` | `src/TwilioSdk/Models/V2ConversationsParticipantsResponse.cs` |
| `ListParticipantByConversationError` | `src/TwilioSdk/Errors/ListParticipantByConversationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### UpdateParticipantInConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateParticipantInConversation(UpdateParticipantInConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV2Participant`
- **Error**: `ApiException<UpdateParticipantInConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateParticipantInConversationRequest` | `src/TwilioSdk/Requests/ConversationsV2ParticipantApi/UpdateParticipantInConversationRequest.cs` |
| `V2ConversationsParticipantsRequest1` | `src/TwilioSdk/Models/V2ConversationsParticipantsRequest1.cs` |
| `ConversationsV2Participant` | `src/TwilioSdk/Models/ConversationsV2Participant.cs` |
| `UpdateParticipantInConversationError` | `src/TwilioSdk/Errors/UpdateParticipantInConversationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


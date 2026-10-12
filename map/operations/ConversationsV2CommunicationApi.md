<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV2CommunicationApi — operations

Accessor: `client.ConversationsV2CommunicationApi` · Source: `src/TwilioSdk/Api/ConversationsV2CommunicationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCommunicationInConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCommunicationInConversation(CreateCommunicationInConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Returns**: `ConversationsV2Communication`
- **Error**: `ApiException<CreateCommunicationInConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCommunicationInConversationRequest` | `src/TwilioSdk/Requests/ConversationsV2CommunicationApi/CreateCommunicationInConversationRequest.cs` |
| `V2ConversationsCommunicationsRequest` | `src/TwilioSdk/Models/V2ConversationsCommunicationsRequest.cs` |
| `ConversationsV2Communication` | `src/TwilioSdk/Models/ConversationsV2Communication.cs` |
| `CreateCommunicationInConversationError` | `src/TwilioSdk/Errors/CreateCommunicationInConversationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchCommunication

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCommunication(FetchCommunicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV2Communication`
- **Error**: `ApiException<FetchCommunicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchCommunicationRequest` | `src/TwilioSdk/Requests/ConversationsV2CommunicationApi/FetchCommunicationRequest.cs` |
| `ConversationsV2Communication` | `src/TwilioSdk/Models/ConversationsV2Communication.cs` |
| `FetchCommunicationError` | `src/TwilioSdk/Errors/FetchCommunicationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### ListCommunicationByConversation

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCommunicationByConversation(ListCommunicationByConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Query params (wire ← C#)**: `channelId` ← `ChannelId`, `pageSize` ← `PageSize`, `pageToken` ← `PageToken`
- **Returns**: `V2ConversationsCommunicationsResponse`
- **Error**: `ApiException<ListCommunicationByConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListCommunicationByConversationRequest` | `src/TwilioSdk/Requests/ConversationsV2CommunicationApi/ListCommunicationByConversationRequest.cs` |
| `V2ConversationsCommunicationsResponse` | `src/TwilioSdk/Models/V2ConversationsCommunicationsResponse.cs` |
| `ListCommunicationByConversationError` | `src/TwilioSdk/Errors/ListCommunicationByConversationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


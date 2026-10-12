<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV2ActionApi — operations

Accessor: `client.ConversationsV2ActionApi` · Source: `src/TwilioSdk/Api/ConversationsV2ActionApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConversationAction

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConversationAction(CreateConversationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationId`, `Body`
- **Returns**: `ConversationsV2Action`
- **Error**: `ApiException<CreateConversationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConversationActionRequest` | `src/TwilioSdk/Requests/ConversationsV2ActionApi/CreateConversationActionRequest.cs` |
| `ConversationsV2SendMessageActionRequest` | `src/TwilioSdk/Models/ConversationsV2SendMessageActionRequest.cs` |
| `ConversationsV2Action` | `src/TwilioSdk/Models/ConversationsV2Action.cs` |
| `CreateConversationActionError` | `src/TwilioSdk/Errors/CreateConversationActionError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchConversationAction

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConversationAction(FetchConversationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationId`, `ActionId`
- **Returns**: `ConversationsV2Action`
- **Error**: `ApiException<FetchConversationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchConversationActionRequest` | `src/TwilioSdk/Requests/ConversationsV2ActionApi/FetchConversationActionRequest.cs` |
| `ConversationsV2Action` | `src/TwilioSdk/Models/ConversationsV2Action.cs` |
| `FetchConversationActionError` | `src/TwilioSdk/Errors/FetchConversationActionError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


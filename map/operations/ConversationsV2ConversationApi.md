<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV2ConversationApi — operations

Accessor: `client.ConversationsV2ConversationApi` · Source: `src/TwilioSdk/Api/ConversationsV2ConversationApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConversationWithConfig

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConversationWithConfig(CreateConversationWithConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV2Conversation`
- **Error**: `ApiException<CreateConversationWithConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 409, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConversationWithConfigRequest` | `src/TwilioSdk/Requests/ConversationsV2ConversationApi/CreateConversationWithConfigRequest.cs` |
| `V2ConversationsRequest` | `src/TwilioSdk/Models/V2ConversationsRequest.cs` |
| `ConversationsV2Conversation` | `src/TwilioSdk/Models/ConversationsV2Conversation.cs` |
| `CreateConversationWithConfigError` | `src/TwilioSdk/Errors/CreateConversationWithConfigError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### DeleteConversationAsync

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConversationAsync(DeleteConversationAsyncRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2OperationAccepted`
- **Error**: `ApiException<DeleteConversationAsyncError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 409, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConversationAsyncRequest` | `src/TwilioSdk/Requests/ConversationsV2ConversationApi/DeleteConversationAsyncRequest.cs` |
| `ConversationsV2OperationAccepted` | `src/TwilioSdk/Models/ConversationsV2OperationAccepted.cs` |
| `DeleteConversationAsyncError` | `src/TwilioSdk/Errors/DeleteConversationAsyncError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchConversation2

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConversation2(FetchConversation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2Conversation`
- **Error**: `ApiException<FetchConversation2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchConversation2Request` | `src/TwilioSdk/Requests/ConversationsV2ConversationApi/FetchConversation2Request.cs` |
| `ConversationsV2Conversation` | `src/TwilioSdk/Models/ConversationsV2Conversation.cs` |
| `FetchConversation2Error` | `src/TwilioSdk/Errors/FetchConversation2Error.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### ListConversationByAccount

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConversationByAccount(ListConversationByAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `channelId` ← `ChannelId`, `pageSize` ← `PageSize`, `pageToken` ← `PageToken`
- **Returns**: `V2ConversationsResponse`
- **Error**: `ApiException<ListConversationByAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListConversationByAccountRequest` | `src/TwilioSdk/Requests/ConversationsV2ConversationApi/ListConversationByAccountRequest.cs` |
| `Status31` | `src/TwilioSdk/Models/Enums/Status31.cs` |
| `V2ConversationsResponse` | `src/TwilioSdk/Models/V2ConversationsResponse.cs` |
| `ListConversationByAccountError` | `src/TwilioSdk/Errors/ListConversationByAccountError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### PatchConversationById

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `PatchConversationById(PatchConversationByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2Conversation`
- **Error**: `ApiException<PatchConversationByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `PatchConversationByIdRequest` | `src/TwilioSdk/Requests/ConversationsV2ConversationApi/PatchConversationByIdRequest.cs` |
| `V2ConversationsRequest2` | `src/TwilioSdk/Models/V2ConversationsRequest2.cs` |
| `ConversationsV2Conversation` | `src/TwilioSdk/Models/ConversationsV2Conversation.cs` |
| `PatchConversationByIdError` | `src/TwilioSdk/Errors/PatchConversationByIdError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### UpdateConversationById

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConversationById(UpdateConversationByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2Conversation`
- **Error**: `ApiException<UpdateConversationByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConversationByIdRequest` | `src/TwilioSdk/Requests/ConversationsV2ConversationApi/UpdateConversationByIdRequest.cs` |
| `V2ConversationsRequest1` | `src/TwilioSdk/Models/V2ConversationsRequest1.cs` |
| `ConversationsV2Conversation` | `src/TwilioSdk/Models/ConversationsV2Conversation.cs` |
| `UpdateConversationByIdError` | `src/TwilioSdk/Errors/UpdateConversationByIdError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


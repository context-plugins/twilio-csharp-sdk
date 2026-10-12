<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV2Operation — operations

Accessor: `client.ConversationsV2Operation` · Source: `src/TwilioSdk/Api/ConversationsV2Operation.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchOperationStatus

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchOperationStatus(FetchOperationStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2OperationStatus`
- **Error**: `ApiException<FetchOperationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchOperationStatusRequest` | `src/TwilioSdk/Requests/ConversationsV2Operation/FetchOperationStatusRequest.cs` |
| `ConversationsV2OperationStatus` | `src/TwilioSdk/Models/ConversationsV2OperationStatus.cs` |
| `FetchOperationStatusError` | `src/TwilioSdk/Errors/FetchOperationStatusError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


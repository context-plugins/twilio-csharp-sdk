<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1SenderIdRegistrationEmbeddedSession — operations

Accessor: `client.NumbersV1SenderIdRegistrationEmbeddedSession` · Source: `src/TwilioSdk/Api/NumbersV1SenderIdRegistrationEmbeddedSession.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSenderIdRegistrationEmbeddedSession

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSenderIdRegistrationEmbeddedSession(CreateSenderIdRegistrationEmbeddedSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`, `Body`
- **Returns**: `NumbersV1CreateEmbeddedSessionResponse`
- **Error**: `ApiException<CreateSenderIdRegistrationEmbeddedSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 409, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSenderIdRegistrationEmbeddedSessionRequest` | `src/TwilioSdk/Requests/NumbersV1SenderIdRegistrationEmbeddedSession/CreateSenderIdRegistrationEmbeddedSessionRequest.cs` |
| `NumbersV1CreateEmbeddedSessionRequest` | `src/TwilioSdk/Models/NumbersV1CreateEmbeddedSessionRequest.cs` |
| `NumbersV1CreateEmbeddedSessionResponse` | `src/TwilioSdk/Models/NumbersV1CreateEmbeddedSessionResponse.cs` |
| `CreateSenderIdRegistrationEmbeddedSessionError` | `src/TwilioSdk/Errors/CreateSenderIdRegistrationEmbeddedSessionError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


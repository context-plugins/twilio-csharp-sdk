<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1SenderIdRegistration — operations

Accessor: `client.NumbersV1SenderIdRegistration` · Source: `src/TwilioSdk/Api/NumbersV1SenderIdRegistration.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSenderIdRegistration

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSenderIdRegistration(CreateSenderIdRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `NumbersV1CreateEmbeddedRegistrationResponse`
- **Error**: `ApiException<CreateSenderIdRegistrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSenderIdRegistrationRequest` | `src/TwilioSdk/Requests/NumbersV1SenderIdRegistration/CreateSenderIdRegistrationRequest.cs` |
| `NumbersV1CreateEmbeddedRegistrationRequest` | `src/TwilioSdk/Models/NumbersV1CreateEmbeddedRegistrationRequest.cs` |
| `NumbersV1CreateEmbeddedRegistrationResponse` | `src/TwilioSdk/Models/NumbersV1CreateEmbeddedRegistrationResponse.cs` |
| `CreateSenderIdRegistrationError` | `src/TwilioSdk/Errors/CreateSenderIdRegistrationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


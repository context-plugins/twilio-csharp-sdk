<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV3TypingIndicator — operations

Accessor: `client.MessagingV3TypingIndicator` · Source: `src/TwilioSdk/Api/MessagingV3TypingIndicator.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateV3TypingIndicator

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateV3TypingIndicator(CreateV3TypingIndicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `V2IndicatorsTypingJsonResponse`
- **Error**: `ApiException<CreateV3TypingIndicatorError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 401, 403] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateV3TypingIndicatorRequest` | `src/TwilioSdk/Requests/MessagingV3TypingIndicator/CreateV3TypingIndicatorRequest.cs` |
| `TypingIndicatorRequest` | `src/TwilioSdk/Models/OneOf/TypingIndicatorRequest.cs` |
| `V2IndicatorsTypingJsonResponse` | `src/TwilioSdk/Models/V2IndicatorsTypingJsonResponse.cs` |
| `CreateV3TypingIndicatorError` | `src/TwilioSdk/Errors/CreateV3TypingIndicatorError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


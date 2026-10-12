<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV2TypingIndicator — operations

Accessor: `client.MessagingV2TypingIndicator` · Source: `src/TwilioSdk/Api/MessagingV2TypingIndicator.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTypingIndicator

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTypingIndicator(CreateTypingIndicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Channel`, `MessageId`
- **Returns**: `V2IndicatorsTypingJsonResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTypingIndicatorRequest` | `src/TwilioSdk/Requests/MessagingV2TypingIndicator/CreateTypingIndicatorRequest.cs` |
| `Channel` | `src/TwilioSdk/Models/Enums/Channel.cs` |
| `V2IndicatorsTypingJsonResponse` | `src/TwilioSdk/Models/V2IndicatorsTypingJsonResponse.cs` |


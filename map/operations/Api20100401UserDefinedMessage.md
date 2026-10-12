<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401UserDefinedMessage — operations

Accessor: `client.Api20100401UserDefinedMessage` · Source: `src/TwilioSdk/Api/Api20100401UserDefinedMessage.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUserDefinedMessage

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateUserDefinedMessage(CreateUserDefinedMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Content`
- **Returns**: `ApiV2010AccountCallUserDefinedMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateUserDefinedMessageRequest` | `src/TwilioSdk/Requests/Api20100401UserDefinedMessage/CreateUserDefinedMessageRequest.cs` |
| `ApiV2010AccountCallUserDefinedMessage` | `src/TwilioSdk/Models/ApiV2010AccountCallUserDefinedMessage.cs` |


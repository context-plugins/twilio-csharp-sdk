<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401ValidationRequest — operations

Accessor: `client.Api20100401ValidationRequest` · Source: `src/TwilioSdk/Api/Api20100401ValidationRequest.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateValidationRequest

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateValidationRequest(CreateValidationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `PhoneNumber`
- **Returns**: `ApiV2010AccountValidationRequest`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateValidationRequest` | `src/TwilioSdk/Requests/Api20100401ValidationRequest/CreateValidationRequest.cs` |
| `StatusCallbackMethod15` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod15.cs` |
| `ApiV2010AccountValidationRequest` | `src/TwilioSdk/Models/ApiV2010AccountValidationRequest.cs` |


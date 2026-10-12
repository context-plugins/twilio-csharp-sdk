<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401DependentPhoneNumber — operations

Accessor: `client.Api20100401DependentPhoneNumber` · Source: `src/TwilioSdk/Api/Api20100401DependentPhoneNumber.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListDependentPhoneNumber

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListDependentPhoneNumber(ListDependentPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `AddressSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListDependentPhoneNumberResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListDependentPhoneNumberRequest` | `src/TwilioSdk/Requests/Api20100401DependentPhoneNumber/ListDependentPhoneNumberRequest.cs` |
| `ListDependentPhoneNumberResponse` | `src/TwilioSdk/Models/ListDependentPhoneNumberResponse.cs` |


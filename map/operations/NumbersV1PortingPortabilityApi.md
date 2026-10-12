<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1PortingPortabilityApi — operations

Accessor: `client.NumbersV1PortingPortabilityApi` · Source: `src/TwilioSdk/Api/NumbersV1PortingPortabilityApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchPortingPortability

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPortingPortability(FetchPortingPortabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`
- **Query params (wire ← C#)**: `TargetAccountSid` ← `TargetAccountSid`, `AddressSid` ← `AddressSid`
- **Returns**: `NumbersV1PortingPortability`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPortingPortabilityRequest` | `src/TwilioSdk/Requests/NumbersV1PortingPortabilityApi/FetchPortingPortabilityRequest.cs` |
| `NumbersV1PortingPortability` | `src/TwilioSdk/Models/NumbersV1PortingPortability.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Balance — operations

Accessor: `client.Api20100401Balance` · Source: `src/TwilioSdk/Api/Api20100401Balance.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchBalance

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchBalance(FetchBalanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Returns**: `ApiV2010AccountBalance`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchBalanceRequest` | `src/TwilioSdk/Requests/Api20100401Balance/FetchBalanceRequest.cs` |
| `ApiV2010AccountBalance` | `src/TwilioSdk/Models/ApiV2010AccountBalance.cs` |


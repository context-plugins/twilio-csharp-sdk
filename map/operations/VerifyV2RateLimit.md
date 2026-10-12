<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2RateLimit — operations

Accessor: `client.VerifyV2RateLimit` · Source: `src/TwilioSdk/Api/VerifyV2RateLimit.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRateLimit

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateRateLimit(CreateRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `UniqueName`
- **Returns**: `VerifyV2ServiceRateLimit`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRateLimitRequest` | `src/TwilioSdk/Requests/VerifyV2RateLimit/CreateRateLimitRequest.cs` |
| `VerifyV2ServiceRateLimit` | `src/TwilioSdk/Models/VerifyV2ServiceRateLimit.cs` |

### DeleteRateLimit

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRateLimit(DeleteRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRateLimitRequest` | `src/TwilioSdk/Requests/VerifyV2RateLimit/DeleteRateLimitRequest.cs` |

### FetchRateLimit

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRateLimit(FetchRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `VerifyV2ServiceRateLimit`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRateLimitRequest` | `src/TwilioSdk/Requests/VerifyV2RateLimit/FetchRateLimitRequest.cs` |
| `VerifyV2ServiceRateLimit` | `src/TwilioSdk/Models/VerifyV2ServiceRateLimit.cs` |

### ListRateLimit

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRateLimit(ListRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRateLimitResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRateLimitRequest` | `src/TwilioSdk/Requests/VerifyV2RateLimit/ListRateLimitRequest.cs` |
| `ListRateLimitResponse` | `src/TwilioSdk/Models/ListRateLimitResponse.cs` |

### UpdateRateLimit

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRateLimit(UpdateRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `VerifyV2ServiceRateLimit`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRateLimitRequest` | `src/TwilioSdk/Requests/VerifyV2RateLimit/UpdateRateLimitRequest.cs` |
| `VerifyV2ServiceRateLimit` | `src/TwilioSdk/Models/VerifyV2ServiceRateLimit.cs` |


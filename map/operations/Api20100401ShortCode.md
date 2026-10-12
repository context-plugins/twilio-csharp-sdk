<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401ShortCode — operations

Accessor: `client.Api20100401ShortCode` · Source: `src/TwilioSdk/Api/Api20100401ShortCode.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchShortCode

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchShortCode(FetchShortCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountShortCode`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchShortCodeRequest` | `src/TwilioSdk/Requests/Api20100401ShortCode/FetchShortCodeRequest.cs` |
| `ApiV2010AccountShortCode` | `src/TwilioSdk/Models/ApiV2010AccountShortCode.cs` |

### ListShortCode

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListShortCode(ListShortCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `ShortCode` ← `ShortCode`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListShortCodeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListShortCodeRequest` | `src/TwilioSdk/Requests/Api20100401ShortCode/ListShortCodeRequest.cs` |
| `ListShortCodeResponse` | `src/TwilioSdk/Models/ListShortCodeResponse.cs` |

### UpdateShortCode

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateShortCode(UpdateShortCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountShortCode`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateShortCodeRequest` | `src/TwilioSdk/Requests/Api20100401ShortCode/UpdateShortCodeRequest.cs` |
| `SmsMethod14` | `src/TwilioSdk/Models/Enums/SmsMethod14.cs` |
| `SmsFallbackMethod14` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod14.cs` |
| `ApiV2010AccountShortCode` | `src/TwilioSdk/Models/ApiV2010AccountShortCode.cs` |


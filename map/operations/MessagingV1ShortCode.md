<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1ShortCode — operations

Accessor: `client.MessagingV1ShortCode` · Source: `src/TwilioSdk/Api/MessagingV1ShortCode.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateShortCode

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateShortCode(CreateShortCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `ShortCodeSid`
- **Returns**: `MessagingV1ServiceShortCode`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateShortCodeRequest` | `src/TwilioSdk/Requests/MessagingV1ShortCode/CreateShortCodeRequest.cs` |
| `MessagingV1ServiceShortCode` | `src/TwilioSdk/Models/MessagingV1ServiceShortCode.cs` |

### DeleteShortCode

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteShortCode(DeleteShortCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteShortCodeRequest` | `src/TwilioSdk/Requests/MessagingV1ShortCode/DeleteShortCodeRequest.cs` |

### FetchShortCode2

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchShortCode2(FetchShortCode2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `MessagingV1ServiceShortCode`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchShortCode2Request` | `src/TwilioSdk/Requests/MessagingV1ShortCode/FetchShortCode2Request.cs` |
| `MessagingV1ServiceShortCode` | `src/TwilioSdk/Models/MessagingV1ServiceShortCode.cs` |

### ListShortCode2

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListShortCode2(ListShortCode2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListShortCodeResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListShortCode2Request` | `src/TwilioSdk/Requests/MessagingV1ShortCode/ListShortCode2Request.cs` |
| `ListShortCodeResponse1` | `src/TwilioSdk/Models/ListShortCodeResponse1.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProxyV1PhoneNumber — operations

Accessor: `client.ProxyV1PhoneNumber` · Source: `src/TwilioSdk/Api/ProxyV1PhoneNumber.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePhoneNumber2

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePhoneNumber2(CreatePhoneNumber2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Returns**: `ProxyV1ServicePhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePhoneNumber2Request` | `src/TwilioSdk/Requests/ProxyV1PhoneNumber/CreatePhoneNumber2Request.cs` |
| `ProxyV1ServicePhoneNumber` | `src/TwilioSdk/Models/ProxyV1ServicePhoneNumber.cs` |

### DeletePhoneNumber2

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeletePhoneNumber2(DeletePhoneNumber2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeletePhoneNumber2Request` | `src/TwilioSdk/Requests/ProxyV1PhoneNumber/DeletePhoneNumber2Request.cs` |

### FetchPhoneNumber4

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPhoneNumber4(FetchPhoneNumber4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `ProxyV1ServicePhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPhoneNumber4Request` | `src/TwilioSdk/Requests/ProxyV1PhoneNumber/FetchPhoneNumber4Request.cs` |
| `ProxyV1ServicePhoneNumber` | `src/TwilioSdk/Models/ProxyV1ServicePhoneNumber.cs` |

### ListPhoneNumber2

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPhoneNumber2(ListPhoneNumber2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListPhoneNumberResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPhoneNumber2Request` | `src/TwilioSdk/Requests/ProxyV1PhoneNumber/ListPhoneNumber2Request.cs` |
| `ListPhoneNumberResponse1` | `src/TwilioSdk/Models/ListPhoneNumberResponse1.cs` |

### UpdatePhoneNumber

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdatePhoneNumber(UpdatePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `ProxyV1ServicePhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdatePhoneNumberRequest` | `src/TwilioSdk/Requests/ProxyV1PhoneNumber/UpdatePhoneNumberRequest.cs` |
| `ProxyV1ServicePhoneNumber` | `src/TwilioSdk/Models/ProxyV1ServicePhoneNumber.cs` |


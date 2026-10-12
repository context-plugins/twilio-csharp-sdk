<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1PhoneNumber — operations

Accessor: `client.MessagingV1PhoneNumber` · Source: `src/TwilioSdk/Api/MessagingV1PhoneNumber.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePhoneNumber

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePhoneNumber(CreatePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `PhoneNumberSid`
- **Returns**: `MessagingV1ServicePhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePhoneNumberRequest` | `src/TwilioSdk/Requests/MessagingV1PhoneNumber/CreatePhoneNumberRequest.cs` |
| `MessagingV1ServicePhoneNumber` | `src/TwilioSdk/Models/MessagingV1ServicePhoneNumber.cs` |

### DeletePhoneNumber

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeletePhoneNumber(DeletePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeletePhoneNumberRequest` | `src/TwilioSdk/Requests/MessagingV1PhoneNumber/DeletePhoneNumberRequest.cs` |

### FetchPhoneNumber

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPhoneNumber(FetchPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `MessagingV1ServicePhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPhoneNumberRequest` | `src/TwilioSdk/Requests/MessagingV1PhoneNumber/FetchPhoneNumberRequest.cs` |
| `MessagingV1ServicePhoneNumber` | `src/TwilioSdk/Models/MessagingV1ServicePhoneNumber.cs` |

### ListPhoneNumber

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPhoneNumber(ListPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListPhoneNumberResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPhoneNumberRequest` | `src/TwilioSdk/Requests/MessagingV1PhoneNumber/ListPhoneNumberRequest.cs` |
| `ListPhoneNumberResponse` | `src/TwilioSdk/Models/ListPhoneNumberResponse.cs` |


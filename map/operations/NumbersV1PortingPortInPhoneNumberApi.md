<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1PortingPortInPhoneNumberApi — operations

Accessor: `client.NumbersV1PortingPortInPhoneNumberApi` · Source: `src/TwilioSdk/Api/NumbersV1PortingPortInPhoneNumberApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeletePortingPortInPhoneNumber

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeletePortingPortInPhoneNumber(DeletePortingPortInPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PortInRequestSid`, `PhoneNumberSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeletePortingPortInPhoneNumberRequest` | `src/TwilioSdk/Requests/NumbersV1PortingPortInPhoneNumberApi/DeletePortingPortInPhoneNumberRequest.cs` |

### FetchPortingPortInPhoneNumber

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPortingPortInPhoneNumber(FetchPortingPortInPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PortInRequestSid`, `PhoneNumberSid`
- **Returns**: `NumbersV1PortingPortInPhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPortingPortInPhoneNumberRequest` | `src/TwilioSdk/Requests/NumbersV1PortingPortInPhoneNumberApi/FetchPortingPortInPhoneNumberRequest.cs` |
| `NumbersV1PortingPortInPhoneNumber` | `src/TwilioSdk/Models/NumbersV1PortingPortInPhoneNumber.cs` |


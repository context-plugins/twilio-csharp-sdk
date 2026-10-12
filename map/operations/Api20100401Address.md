<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Address — operations

Accessor: `client.Api20100401Address` · Source: `src/TwilioSdk/Api/Api20100401Address.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateAddress(CreateAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CustomerName`, `Street`, `City`, `Region`, `PostalCode`, `IsoCountry`
- **Returns**: `ApiV2010AccountAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAddressRequest` | `src/TwilioSdk/Requests/Api20100401Address/CreateAddressRequest.cs` |
| `ApiV2010AccountAddress` | `src/TwilioSdk/Models/ApiV2010AccountAddress.cs` |

### DeleteAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteAddress(DeleteAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAddressRequest` | `src/TwilioSdk/Requests/Api20100401Address/DeleteAddressRequest.cs` |

### FetchAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAddress(FetchAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAddressRequest` | `src/TwilioSdk/Requests/Api20100401Address/FetchAddressRequest.cs` |
| `ApiV2010AccountAddress` | `src/TwilioSdk/Models/ApiV2010AccountAddress.cs` |

### ListAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAddress(ListAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `CustomerName` ← `CustomerName`, `FriendlyName` ← `FriendlyName`, `EmergencyEnabled` ← `EmergencyEnabled`, `IsoCountry` ← `IsoCountry`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAddressResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAddressRequest` | `src/TwilioSdk/Requests/Api20100401Address/ListAddressRequest.cs` |
| `ListAddressResponse` | `src/TwilioSdk/Models/ListAddressResponse.cs` |

### UpdateAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateAddress(UpdateAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAddressRequest` | `src/TwilioSdk/Requests/Api20100401Address/UpdateAddressRequest.cs` |
| `ApiV2010AccountAddress` | `src/TwilioSdk/Models/ApiV2010AccountAddress.cs` |


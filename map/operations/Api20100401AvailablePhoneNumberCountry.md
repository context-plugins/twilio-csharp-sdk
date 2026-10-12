<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AvailablePhoneNumberCountry — operations

Accessor: `client.Api20100401AvailablePhoneNumberCountry` · Source: `src/TwilioSdk/Api/Api20100401AvailablePhoneNumberCountry.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchAvailablePhoneNumberCountry

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAvailablePhoneNumberCountry(FetchAvailablePhoneNumberCountryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CountryCode`
- **Returns**: `ApiV2010AccountAvailablePhoneNumberCountry`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAvailablePhoneNumberCountryRequest` | `src/TwilioSdk/Requests/Api20100401AvailablePhoneNumberCountry/FetchAvailablePhoneNumberCountryRequest.cs` |
| `ApiV2010AccountAvailablePhoneNumberCountry` | `src/TwilioSdk/Models/ApiV2010AccountAvailablePhoneNumberCountry.cs` |

### ListAvailablePhoneNumberCountry

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAvailablePhoneNumberCountry(ListAvailablePhoneNumberCountryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAvailablePhoneNumberCountryResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAvailablePhoneNumberCountryRequest` | `src/TwilioSdk/Requests/Api20100401AvailablePhoneNumberCountry/ListAvailablePhoneNumberCountryRequest.cs` |
| `ListAvailablePhoneNumberCountryResponse` | `src/TwilioSdk/Models/ListAvailablePhoneNumberCountryResponse.cs` |


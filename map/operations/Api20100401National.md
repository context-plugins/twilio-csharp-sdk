<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401National — operations

Accessor: `client.Api20100401National` · Source: `src/TwilioSdk/Api/Api20100401National.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAvailablePhoneNumberNational

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAvailablePhoneNumberNational(ListAvailablePhoneNumberNationalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CountryCode`
- **Query params (wire ← C#)**: `AreaCode` ← `AreaCode`, `Contains` ← `Contains`, `SmsEnabled` ← `SmsEnabled`, `MmsEnabled` ← `MmsEnabled`, `VoiceEnabled` ← `VoiceEnabled`, `ExcludeAllAddressRequired` ← `ExcludeAllAddressRequired`, `ExcludeLocalAddressRequired` ← `ExcludeLocalAddressRequired`, `ExcludeForeignAddressRequired` ← `ExcludeForeignAddressRequired`, `Beta` ← `Beta`, `NearNumber` ← `NearNumber`, `NearLatLong` ← `NearLatLong`, `Distance` ← `Distance`, `InPostalCode` ← `InPostalCode`, `InRegion` ← `InRegion`, `InRateCenter` ← `InRateCenter`, `InLata` ← `InLata`, `InLocality` ← `InLocality`, `FaxEnabled` ← `FaxEnabled`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAvailablePhoneNumberNationalResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAvailablePhoneNumberNationalRequest` | `src/TwilioSdk/Requests/Api20100401National/ListAvailablePhoneNumberNationalRequest.cs` |
| `ListAvailablePhoneNumberNationalResponse` | `src/TwilioSdk/Models/ListAvailablePhoneNumberNationalResponse.cs` |


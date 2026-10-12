<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401TollFree — operations

Accessor: `client.Api20100401TollFree` · Source: `src/TwilioSdk/Api/Api20100401TollFree.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAvailablePhoneNumberTollFree

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAvailablePhoneNumberTollFree(ListAvailablePhoneNumberTollFreeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CountryCode`
- **Query params (wire ← C#)**: `AreaCode` ← `AreaCode`, `Contains` ← `Contains`, `SmsEnabled` ← `SmsEnabled`, `MmsEnabled` ← `MmsEnabled`, `VoiceEnabled` ← `VoiceEnabled`, `ExcludeAllAddressRequired` ← `ExcludeAllAddressRequired`, `ExcludeLocalAddressRequired` ← `ExcludeLocalAddressRequired`, `ExcludeForeignAddressRequired` ← `ExcludeForeignAddressRequired`, `Beta` ← `Beta`, `NearNumber` ← `NearNumber`, `NearLatLong` ← `NearLatLong`, `Distance` ← `Distance`, `InPostalCode` ← `InPostalCode`, `InRegion` ← `InRegion`, `InRateCenter` ← `InRateCenter`, `InLata` ← `InLata`, `InLocality` ← `InLocality`, `FaxEnabled` ← `FaxEnabled`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAvailablePhoneNumberTollFreeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAvailablePhoneNumberTollFreeRequest` | `src/TwilioSdk/Requests/Api20100401TollFree/ListAvailablePhoneNumberTollFreeRequest.cs` |
| `ListAvailablePhoneNumberTollFreeResponse` | `src/TwilioSdk/Models/ListAvailablePhoneNumberTollFreeResponse.cs` |


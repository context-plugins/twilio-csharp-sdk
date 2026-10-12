<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401SharedCost — operations

Accessor: `client.Api20100401SharedCost` · Source: `src/TwilioSdk/Api/Api20100401SharedCost.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAvailablePhoneNumberSharedCost

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAvailablePhoneNumberSharedCost(ListAvailablePhoneNumberSharedCostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CountryCode`
- **Query params (wire ← C#)**: `AreaCode` ← `AreaCode`, `Contains` ← `Contains`, `SmsEnabled` ← `SmsEnabled`, `MmsEnabled` ← `MmsEnabled`, `VoiceEnabled` ← `VoiceEnabled`, `ExcludeAllAddressRequired` ← `ExcludeAllAddressRequired`, `ExcludeLocalAddressRequired` ← `ExcludeLocalAddressRequired`, `ExcludeForeignAddressRequired` ← `ExcludeForeignAddressRequired`, `Beta` ← `Beta`, `NearNumber` ← `NearNumber`, `NearLatLong` ← `NearLatLong`, `Distance` ← `Distance`, `InPostalCode` ← `InPostalCode`, `InRegion` ← `InRegion`, `InRateCenter` ← `InRateCenter`, `InLata` ← `InLata`, `InLocality` ← `InLocality`, `FaxEnabled` ← `FaxEnabled`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAvailablePhoneNumberSharedCostResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAvailablePhoneNumberSharedCostRequest` | `src/TwilioSdk/Requests/Api20100401SharedCost/ListAvailablePhoneNumberSharedCostRequest.cs` |
| `ListAvailablePhoneNumberSharedCostResponse` | `src/TwilioSdk/Models/ListAvailablePhoneNumberSharedCostResponse.cs` |


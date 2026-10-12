<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401MachineToMachine — operations

Accessor: `client.Api20100401MachineToMachine` · Source: `src/TwilioSdk/Api/Api20100401MachineToMachine.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAvailablePhoneNumberMachineToMachine

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAvailablePhoneNumberMachineToMachine(ListAvailablePhoneNumberMachineToMachineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CountryCode`
- **Query params (wire ← C#)**: `AreaCode` ← `AreaCode`, `Contains` ← `Contains`, `SmsEnabled` ← `SmsEnabled`, `MmsEnabled` ← `MmsEnabled`, `VoiceEnabled` ← `VoiceEnabled`, `ExcludeAllAddressRequired` ← `ExcludeAllAddressRequired`, `ExcludeLocalAddressRequired` ← `ExcludeLocalAddressRequired`, `ExcludeForeignAddressRequired` ← `ExcludeForeignAddressRequired`, `Beta` ← `Beta`, `NearNumber` ← `NearNumber`, `NearLatLong` ← `NearLatLong`, `Distance` ← `Distance`, `InPostalCode` ← `InPostalCode`, `InRegion` ← `InRegion`, `InRateCenter` ← `InRateCenter`, `InLata` ← `InLata`, `InLocality` ← `InLocality`, `FaxEnabled` ← `FaxEnabled`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAvailablePhoneNumberMachineToMachineResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAvailablePhoneNumberMachineToMachineRequest` | `src/TwilioSdk/Requests/Api20100401MachineToMachine/ListAvailablePhoneNumberMachineToMachineRequest.cs` |
| `ListAvailablePhoneNumberMachineToMachineResponse` | `src/TwilioSdk/Models/ListAvailablePhoneNumberMachineToMachineResponse.cs` |


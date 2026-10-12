<!-- Generated file — do not edit; regenerated with the SDK. -->

# LookupsV1PhoneNumberApi — operations

Accessor: `client.LookupsV1PhoneNumberApi` · Source: `src/TwilioSdk/Api/LookupsV1PhoneNumberApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchPhoneNumber2

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPhoneNumber2(FetchPhoneNumber2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`
- **Query params (wire ← C#)**: `CountryCode` ← `CountryCode`, `Type` ← `Type`, `AddOns` ← `AddOns`, `AddOnsData` ← `AddOnsData`
- **Returns**: `LookupsV1PhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPhoneNumber2Request` | `src/TwilioSdk/Requests/LookupsV1PhoneNumberApi/FetchPhoneNumber2Request.cs` |
| `LookupsV1PhoneNumber` | `src/TwilioSdk/Models/LookupsV1PhoneNumber.cs` |


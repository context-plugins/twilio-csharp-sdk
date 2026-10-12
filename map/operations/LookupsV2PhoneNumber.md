<!-- Generated file — do not edit; regenerated with the SDK. -->

# LookupsV2PhoneNumber — operations

Accessor: `client.LookupsV2PhoneNumber` · Source: `src/TwilioSdk/Api/LookupsV2PhoneNumber.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchPhoneNumber3

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPhoneNumber3(FetchPhoneNumber3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`
- **Query params (wire ← C#)**: `Fields` ← `Fields`, `CountryCode` ← `CountryCode`, `FirstName` ← `FirstName`, `LastName` ← `LastName`, `AddressLine1` ← `AddressLine1`, `AddressLine2` ← `AddressLine2`, `City` ← `City`, `State` ← `State`, `PostalCode` ← `PostalCode`, `AddressCountryCode` ← `AddressCountryCode`, `NationalId` ← `NationalId`, `DateOfBirth` ← `DateOfBirth`, `LastVerifiedDate` ← `LastVerifiedDate`, `VerificationSid` ← `VerificationSid`, `PartnerSubId` ← `PartnerSubId`
- **Returns**: `LookupResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPhoneNumber3Request` | `src/TwilioSdk/Requests/LookupsV2PhoneNumber/FetchPhoneNumber3Request.cs` |
| `LookupResponse` | `src/TwilioSdk/Models/LookupResponse.cs` |


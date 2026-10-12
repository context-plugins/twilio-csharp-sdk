<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2Regulation — operations

Accessor: `client.NumbersV2Regulation` · Source: `src/TwilioSdk/Api/NumbersV2Regulation.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchRegulation

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRegulation(FetchRegulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Query params (wire ← C#)**: `IncludeConstraints` ← `IncludeConstraints`
- **Returns**: `NumbersV2RegulatoryComplianceRegulation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRegulationRequest` | `src/TwilioSdk/Requests/NumbersV2Regulation/FetchRegulationRequest.cs` |
| `NumbersV2RegulatoryComplianceRegulation` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceRegulation.cs` |

### ListRegulation

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRegulation(ListRegulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `EndUserType` ← `EndUserType`, `IsoCountry` ← `IsoCountry`, `NumberType` ← `NumberType`, `IncludeConstraints` ← `IncludeConstraints`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRegulationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRegulationRequest` | `src/TwilioSdk/Requests/NumbersV2Regulation/ListRegulationRequest.cs` |
| `RegulationEnumEndUserType` | `src/TwilioSdk/Models/Enums/RegulationEnumEndUserType.cs` |
| `ListRegulationResponse` | `src/TwilioSdk/Models/ListRegulationResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AssignedAddOn — operations

Accessor: `client.Api20100401AssignedAddOn` · Source: `src/TwilioSdk/Api/Api20100401AssignedAddOn.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIncomingPhoneNumberAssignedAddOn

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateIncomingPhoneNumberAssignedAddOn(CreateIncomingPhoneNumberAssignedAddOnRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ResourceSid`, `InstalledAddOnSid`
- **Returns**: `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberAssignedAddOn`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIncomingPhoneNumberAssignedAddOnRequest` | `src/TwilioSdk/Requests/Api20100401AssignedAddOn/CreateIncomingPhoneNumberAssignedAddOnRequest.cs` |
| `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberAssignedAddOn` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberAssignedAddOn.cs` |

### DeleteIncomingPhoneNumberAssignedAddOn

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteIncomingPhoneNumberAssignedAddOn(DeleteIncomingPhoneNumberAssignedAddOnRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ResourceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIncomingPhoneNumberAssignedAddOnRequest` | `src/TwilioSdk/Requests/Api20100401AssignedAddOn/DeleteIncomingPhoneNumberAssignedAddOnRequest.cs` |

### FetchIncomingPhoneNumberAssignedAddOn

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchIncomingPhoneNumberAssignedAddOn(FetchIncomingPhoneNumberAssignedAddOnRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ResourceSid`, `Sid`
- **Returns**: `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberAssignedAddOn`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchIncomingPhoneNumberAssignedAddOnRequest` | `src/TwilioSdk/Requests/Api20100401AssignedAddOn/FetchIncomingPhoneNumberAssignedAddOnRequest.cs` |
| `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberAssignedAddOn` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberAssignedAddOn.cs` |

### ListIncomingPhoneNumberAssignedAddOn

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListIncomingPhoneNumberAssignedAddOn(ListIncomingPhoneNumberAssignedAddOnRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ResourceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListIncomingPhoneNumberAssignedAddOnResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListIncomingPhoneNumberAssignedAddOnRequest` | `src/TwilioSdk/Requests/Api20100401AssignedAddOn/ListIncomingPhoneNumberAssignedAddOnRequest.cs` |
| `ListIncomingPhoneNumberAssignedAddOnResponse` | `src/TwilioSdk/Models/ListIncomingPhoneNumberAssignedAddOnResponse.cs` |


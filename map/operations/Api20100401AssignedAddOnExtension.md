<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AssignedAddOnExtension — operations

Accessor: `client.Api20100401AssignedAddOnExtension` · Source: `src/TwilioSdk/Api/Api20100401AssignedAddOnExtension.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchIncomingPhoneNumberAssignedAddOnExtension

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchIncomingPhoneNumberAssignedAddOnExtension(FetchIncomingPhoneNumberAssignedAddOnExtensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ResourceSid`, `AssignedAddOnSid`, `Sid`
- **Returns**: `IncomingPhoneNumberAssignedAddOnExtension`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchIncomingPhoneNumberAssignedAddOnExtensionRequest` | `src/TwilioSdk/Requests/Api20100401AssignedAddOnExtension/FetchIncomingPhoneNumberAssignedAddOnExtensionRequest.cs` |
| `IncomingPhoneNumberAssignedAddOnExtension` | `src/TwilioSdk/Models/IncomingPhoneNumberAssignedAddOnExtension.cs` |

### ListIncomingPhoneNumberAssignedAddOnExtension

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListIncomingPhoneNumberAssignedAddOnExtension(ListIncomingPhoneNumberAssignedAddOnExtensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ResourceSid`, `AssignedAddOnSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListIncomingPhoneNumberAssignedAddOnExtensionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListIncomingPhoneNumberAssignedAddOnExtensionRequest` | `src/TwilioSdk/Requests/Api20100401AssignedAddOnExtension/ListIncomingPhoneNumberAssignedAddOnExtensionRequest.cs` |
| `ListIncomingPhoneNumberAssignedAddOnExtensionResponse` | `src/TwilioSdk/Models/ListIncomingPhoneNumberAssignedAddOnExtensionResponse.cs` |


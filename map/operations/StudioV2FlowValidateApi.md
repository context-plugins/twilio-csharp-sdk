<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2FlowValidateApi — operations

Accessor: `client.StudioV2FlowValidateApi` · Source: `src/TwilioSdk/Api/StudioV2FlowValidateApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UpdateFlowValidate

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateFlowValidate(UpdateFlowValidateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Status`, `Definition`
- **Returns**: `StudioV2FlowValidate`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateFlowValidateRequest` | `src/TwilioSdk/Requests/StudioV2FlowValidateApi/UpdateFlowValidateRequest.cs` |
| `FlowEnumStatus` | `src/TwilioSdk/Models/Enums/FlowEnumStatus.cs` |
| `StudioV2FlowValidate` | `src/TwilioSdk/Models/StudioV2FlowValidate.cs` |


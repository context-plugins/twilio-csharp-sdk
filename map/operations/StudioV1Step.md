<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1Step — operations

Accessor: `client.StudioV1Step` · Source: `src/TwilioSdk/Api/StudioV1Step.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchStep

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchStep(FetchStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `EngagementSid`, `Sid`
- **Returns**: `StudioV1FlowEngagementStep`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchStepRequest` | `src/TwilioSdk/Requests/StudioV1Step/FetchStepRequest.cs` |
| `StudioV1FlowEngagementStep` | `src/TwilioSdk/Models/StudioV1FlowEngagementStep.cs` |

### ListStep

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListStep(ListStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `EngagementSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListStepResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListStepRequest` | `src/TwilioSdk/Requests/StudioV1Step/ListStepRequest.cs` |
| `ListStepResponse` | `src/TwilioSdk/Models/ListStepResponse.cs` |


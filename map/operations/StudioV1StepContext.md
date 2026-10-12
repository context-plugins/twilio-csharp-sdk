<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1StepContext — operations

Accessor: `client.StudioV1StepContext` · Source: `src/TwilioSdk/Api/StudioV1StepContext.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchStepContext

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchStepContext(FetchStepContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `EngagementSid`, `StepSid`
- **Returns**: `StudioV1FlowEngagementStepStepContext`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchStepContextRequest` | `src/TwilioSdk/Requests/StudioV1StepContext/FetchStepContextRequest.cs` |
| `StudioV1FlowEngagementStepStepContext` | `src/TwilioSdk/Models/StudioV1FlowEngagementStepStepContext.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Trigger — operations

Accessor: `client.Api20100401Trigger` · Source: `src/TwilioSdk/Api/Api20100401Trigger.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUsageTrigger

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateUsageTrigger(CreateUsageTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallbackUrl`, `TriggerValue`, `UsageCategory`
- **Returns**: `ApiV2010AccountUsageUsageTrigger`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateUsageTriggerRequest` | `src/TwilioSdk/Requests/Api20100401Trigger/CreateUsageTriggerRequest.cs` |
| `CallbackMethod1` | `src/TwilioSdk/Models/Enums/CallbackMethod1.cs` |
| `UsageTriggerEnumRecurring` | `src/TwilioSdk/Models/Enums/UsageTriggerEnumRecurring.cs` |
| `UsageTriggerEnumTriggerField` | `src/TwilioSdk/Models/Enums/UsageTriggerEnumTriggerField.cs` |
| `ApiV2010AccountUsageUsageTrigger` | `src/TwilioSdk/Models/ApiV2010AccountUsageUsageTrigger.cs` |

### DeleteUsageTrigger

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteUsageTrigger(DeleteUsageTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteUsageTriggerRequest` | `src/TwilioSdk/Requests/Api20100401Trigger/DeleteUsageTriggerRequest.cs` |

### FetchUsageTrigger

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchUsageTrigger(FetchUsageTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountUsageUsageTrigger`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchUsageTriggerRequest` | `src/TwilioSdk/Requests/Api20100401Trigger/FetchUsageTriggerRequest.cs` |
| `ApiV2010AccountUsageUsageTrigger` | `src/TwilioSdk/Models/ApiV2010AccountUsageUsageTrigger.cs` |

### ListUsageTrigger

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageTrigger(ListUsageTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Recurring` ← `Recurring`, `TriggerBy` ← `TriggerBy`, `UsageCategory` ← `UsageCategory`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageTriggerResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageTriggerRequest` | `src/TwilioSdk/Requests/Api20100401Trigger/ListUsageTriggerRequest.cs` |
| `UsageTriggerEnumRecurring` | `src/TwilioSdk/Models/Enums/UsageTriggerEnumRecurring.cs` |
| `UsageTriggerEnumTriggerField` | `src/TwilioSdk/Models/Enums/UsageTriggerEnumTriggerField.cs` |
| `ListUsageTriggerResponse` | `src/TwilioSdk/Models/ListUsageTriggerResponse.cs` |

### UpdateUsageTrigger

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateUsageTrigger(UpdateUsageTriggerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountUsageUsageTrigger`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateUsageTriggerRequest` | `src/TwilioSdk/Requests/Api20100401Trigger/UpdateUsageTriggerRequest.cs` |
| `CallbackMethod1` | `src/TwilioSdk/Models/Enums/CallbackMethod1.cs` |
| `ApiV2010AccountUsageUsageTrigger` | `src/TwilioSdk/Models/ApiV2010AccountUsageUsageTrigger.cs` |


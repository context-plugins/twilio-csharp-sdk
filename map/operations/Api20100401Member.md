<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Member — operations

Accessor: `client.Api20100401Member` · Source: `src/TwilioSdk/Api/Api20100401Member.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchMember

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchMember(FetchMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `QueueSid`, `CallSid`
- **Returns**: `ApiV2010AccountQueueMember`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchMemberRequest` | `src/TwilioSdk/Requests/Api20100401Member/FetchMemberRequest.cs` |
| `ApiV2010AccountQueueMember` | `src/TwilioSdk/Models/ApiV2010AccountQueueMember.cs` |

### ListMember

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListMember(ListMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `QueueSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListMemberResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMemberRequest` | `src/TwilioSdk/Requests/Api20100401Member/ListMemberRequest.cs` |
| `ListMemberResponse` | `src/TwilioSdk/Models/ListMemberResponse.cs` |

### UpdateMember

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateMember(UpdateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `QueueSid`, `CallSid`, `Url`
- **Returns**: `ApiV2010AccountQueueMember`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateMemberRequest` | `src/TwilioSdk/Requests/Api20100401Member/UpdateMemberRequest.cs` |
| `Method2` | `src/TwilioSdk/Models/Enums/Method2.cs` |
| `ApiV2010AccountQueueMember` | `src/TwilioSdk/Models/ApiV2010AccountQueueMember.cs` |


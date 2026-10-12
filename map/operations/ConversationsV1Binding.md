<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1Binding — operations

Accessor: `client.ConversationsV1Binding` · Source: `src/TwilioSdk/Api/ConversationsV1Binding.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteServiceBinding

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceBinding(DeleteServiceBindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceBindingRequest` | `src/TwilioSdk/Requests/ConversationsV1Binding/DeleteServiceBindingRequest.cs` |

### FetchServiceBinding

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceBinding(FetchServiceBindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceBinding`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceBindingRequest` | `src/TwilioSdk/Requests/ConversationsV1Binding/FetchServiceBindingRequest.cs` |
| `ConversationsV1ServiceServiceBinding` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceBinding.cs` |

### ListServiceBinding

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceBinding(ListServiceBindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Query params (wire ← C#)**: `BindingType` ← `BindingType`, `Identity` ← `Identity`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceBindingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceBindingRequest` | `src/TwilioSdk/Requests/ConversationsV1Binding/ListServiceBindingRequest.cs` |
| `ServiceBindingEnumBindingType` | `src/TwilioSdk/Models/Enums/ServiceBindingEnumBindingType.cs` |
| `ListServiceBindingResponse` | `src/TwilioSdk/Models/ListServiceBindingResponse.cs` |


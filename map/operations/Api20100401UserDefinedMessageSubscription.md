<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401UserDefinedMessageSubscription — operations

Accessor: `client.Api20100401UserDefinedMessageSubscription` · Source: `src/TwilioSdk/Api/Api20100401UserDefinedMessageSubscription.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUserDefinedMessageSubscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateUserDefinedMessageSubscription(CreateUserDefinedMessageSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Callback`
- **Returns**: `ApiV2010AccountCallUserDefinedMessageSubscription`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateUserDefinedMessageSubscriptionRequest` | `src/TwilioSdk/Requests/Api20100401UserDefinedMessageSubscription/CreateUserDefinedMessageSubscriptionRequest.cs` |
| `Method3` | `src/TwilioSdk/Models/Enums/Method3.cs` |
| `ApiV2010AccountCallUserDefinedMessageSubscription` | `src/TwilioSdk/Models/ApiV2010AccountCallUserDefinedMessageSubscription.cs` |

### DeleteUserDefinedMessageSubscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteUserDefinedMessageSubscription(DeleteUserDefinedMessageSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteUserDefinedMessageSubscriptionRequest` | `src/TwilioSdk/Requests/Api20100401UserDefinedMessageSubscription/DeleteUserDefinedMessageSubscriptionRequest.cs` |


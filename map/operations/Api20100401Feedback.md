<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Feedback — operations

Accessor: `client.Api20100401Feedback` · Source: `src/TwilioSdk/Api/Api20100401Feedback.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMessageFeedback

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateMessageFeedback(CreateMessageFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `MessageSid`
- **Returns**: `ApiV2010AccountMessageMessageFeedback`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateMessageFeedbackRequest` | `src/TwilioSdk/Requests/Api20100401Feedback/CreateMessageFeedbackRequest.cs` |
| `MessageFeedbackEnumOutcome` | `src/TwilioSdk/Models/Enums/MessageFeedbackEnumOutcome.cs` |
| `ApiV2010AccountMessageMessageFeedback` | `src/TwilioSdk/Models/ApiV2010AccountMessageMessageFeedback.cs` |


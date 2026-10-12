<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1Annotation — operations

Accessor: `client.InsightsV1Annotation` · Source: `src/TwilioSdk/Api/InsightsV1Annotation.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchAnnotation

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAnnotation(FetchAnnotationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CallSid`
- **Returns**: `InsightsV1CallAnnotation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAnnotationRequest` | `src/TwilioSdk/Requests/InsightsV1Annotation/FetchAnnotationRequest.cs` |
| `InsightsV1CallAnnotation` | `src/TwilioSdk/Models/InsightsV1CallAnnotation.cs` |

### UpdateAnnotation

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateAnnotation(UpdateAnnotationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CallSid`
- **Returns**: `InsightsV1CallAnnotation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAnnotationRequest` | `src/TwilioSdk/Requests/InsightsV1Annotation/UpdateAnnotationRequest.cs` |
| `AnnotationEnumAnsweredBy` | `src/TwilioSdk/Models/Enums/AnnotationEnumAnsweredBy.cs` |
| `AnnotationEnumConnectivityIssue` | `src/TwilioSdk/Models/Enums/AnnotationEnumConnectivityIssue.cs` |
| `InsightsV1CallAnnotation` | `src/TwilioSdk/Models/InsightsV1CallAnnotation.cs` |


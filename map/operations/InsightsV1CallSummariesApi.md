<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1CallSummariesApi — operations

Accessor: `client.InsightsV1CallSummariesApi` · Source: `src/TwilioSdk/Api/InsightsV1CallSummariesApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCallSummaries

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCallSummaries(ListCallSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `From` ← `From`, `To` ← `To`, `FromCarrier` ← `FromCarrier`, `ToCarrier` ← `ToCarrier`, `FromCountryCode` ← `FromCountryCode`, `ToCountryCode` ← `ToCountryCode`, `VerifiedCaller` ← `VerifiedCaller`, `HasTag` ← `HasTag`, `StartTime` ← `StartTime`, `EndTime` ← `EndTime`, `CallType` ← `CallType`, `CallState` ← `CallState`, `Direction` ← `Direction`, `ProcessingState` ← `ProcessingState`, `SortBy` ← `SortBy`, `Subaccount` ← `Subaccount`, `AbnormalSession` ← `AbnormalSession`, `AnsweredBy` ← `AnsweredBy`, `AnsweredByAnnotation` ← `AnsweredByAnnotation`, `ConnectivityIssueAnnotation` ← `ConnectivityIssueAnnotation`, `QualityIssueAnnotation` ← `QualityIssueAnnotation`, `SpamAnnotation` ← `SpamAnnotation`, `CallScoreAnnotation` ← `CallScoreAnnotation`, `BrandedEnabled` ← `BrandedEnabled`, `VoiceIntegrityEnabled` ← `VoiceIntegrityEnabled`, `BrandedBundleSid` ← `BrandedBundleSid`, `BrandedLogo` ← `BrandedLogo`, `BrandedType` ← `BrandedType`, `BrandedUseCase` ← `BrandedUseCase`, `BrandedCallReason` ← `BrandedCallReason`, `VoiceIntegrityBundleSid` ← `VoiceIntegrityBundleSid`, `VoiceIntegrityUseCase` ← `VoiceIntegrityUseCase`, `BusinessProfileIdentity` ← `BusinessProfileIdentity`, `BusinessProfileIndustry` ← `BusinessProfileIndustry`, `BusinessProfileBundleSid` ← `BusinessProfileBundleSid`, `BusinessProfileType` ← `BusinessProfileType`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCallSummariesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCallSummariesRequest` | `src/TwilioSdk/Requests/InsightsV1CallSummariesApi/ListCallSummariesRequest.cs` |
| `CallSummariesEnumProcessingStateRequest` | `src/TwilioSdk/Models/Enums/CallSummariesEnumProcessingStateRequest.cs` |
| `CallSummariesEnumSortBy` | `src/TwilioSdk/Models/Enums/CallSummariesEnumSortBy.cs` |
| `CallSummariesEnumAnsweredBy` | `src/TwilioSdk/Models/Enums/CallSummariesEnumAnsweredBy.cs` |
| `ListCallSummariesResponse` | `src/TwilioSdk/Models/ListCallSummariesResponse.cs` |


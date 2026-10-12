<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2VerificationAttemptsSummaryApi — operations

Accessor: `client.VerifyV2VerificationAttemptsSummaryApi` · Source: `src/TwilioSdk/Api/VerifyV2VerificationAttemptsSummaryApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchVerificationAttemptsSummary

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchVerificationAttemptsSummary(FetchVerificationAttemptsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `VerifyServiceSid` ← `VerifyServiceSid`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `Country` ← `Country`, `Channel` ← `Channel`, `DestinationPrefix` ← `DestinationPrefix`
- **Returns**: `VerifyV2VerificationAttemptsSummary`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchVerificationAttemptsSummaryRequest` | `src/TwilioSdk/Requests/VerifyV2VerificationAttemptsSummaryApi/FetchVerificationAttemptsSummaryRequest.cs` |
| `VerificationAttemptsSummaryEnumChannels` | `src/TwilioSdk/Models/Enums/VerificationAttemptsSummaryEnumChannels.cs` |
| `VerifyV2VerificationAttemptsSummary` | `src/TwilioSdk/Models/VerifyV2VerificationAttemptsSummary.cs` |


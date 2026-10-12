using System.Threading.Tasks;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Models;
using TwilioSdk.Models;

namespace TwilioSdk.Errors;

public sealed class FetchLookupRateLimitError : ApiError
{
    private readonly Optional<AccountsCallsRecordingsSidJson201041408Error1> _accountsCallsRecordingsSidJson201041408Error1Value;

    private FetchLookupRateLimitError(Optional<AccountsCallsRecordingsSidJson201041408Error1> accountsCallsRecordingsSidJson201041408Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _accountsCallsRecordingsSidJson201041408Error1Value = accountsCallsRecordingsSidJson201041408Error1Value;
    }

    private static FetchLookupRateLimitError AsAccountsCallsRecordingsSidJson201041408Error1(AccountsCallsRecordingsSidJson201041408Error1 value) =>
        new(Optional<AccountsCallsRecordingsSidJson201041408Error1>.Some(value), default);

    private static FetchLookupRateLimitError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1 value) =>
        _accountsCallsRecordingsSidJson201041408Error1Value.TryGetValue(out value);

    private static Task<FetchLookupRateLimitError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 => response.Json<AccountsCallsRecordingsSidJson201041408Error1>().As(
                AsAccountsCallsRecordingsSidJson201041408Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<FetchLookupRateLimitError> Response { get; } = new(Create);
}

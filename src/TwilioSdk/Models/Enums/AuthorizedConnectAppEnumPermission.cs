using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The set of permissions that you authorized for the Connect App.  Can be: <c>get-all</c> or <c>post-all</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizedConnectAppEnumPermission>))]
public sealed record AuthorizedConnectAppEnumPermission : OpenStringEnum<AuthorizedConnectAppEnumPermission>
{
    private AuthorizedConnectAppEnumPermission(string value) : base(value)
    {
    }

    public static readonly AuthorizedConnectAppEnumPermission GetAll = new("get-all");

    public static readonly AuthorizedConnectAppEnumPermission PostAll = new("post-all");

    public TResult Match<TResult>(Func<TResult> onGetAll, Func<TResult> onPostAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GetAll => onGetAll(),
            _ when this == PostAll => onPostAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onGetAll, Action onPostAll, Action<string> otherwise)
    {
        if (this == GetAll) onGetAll();
        else if (this == PostAll) onPostAll();
        else otherwise(Value);
    }
}

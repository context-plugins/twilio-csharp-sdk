using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The set of permissions that your ConnectApp requests.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectAppEnumPermission>))]
public sealed record ConnectAppEnumPermission : OpenStringEnum<ConnectAppEnumPermission>
{
    private ConnectAppEnumPermission(string value) : base(value)
    {
    }

    public static readonly ConnectAppEnumPermission GetAll = new("get-all");

    public static readonly ConnectAppEnumPermission PostAll = new("post-all");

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

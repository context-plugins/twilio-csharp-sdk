using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AnnotationEnumQualityIssues>))]
public sealed record AnnotationEnumQualityIssues : OpenStringEnum<AnnotationEnumQualityIssues>
{
    private AnnotationEnumQualityIssues(string value) : base(value)
    {
    }

    public static readonly AnnotationEnumQualityIssues UnknownQualityIssue = new("unknown_quality_issue");

    public static readonly AnnotationEnumQualityIssues NoQualityIssue = new("no_quality_issue");

    public static readonly AnnotationEnumQualityIssues LowVolume = new("low_volume");

    public static readonly AnnotationEnumQualityIssues ChoppyRobotic = new("choppy_robotic");

    public static readonly AnnotationEnumQualityIssues Echo = new("echo");

    public static readonly AnnotationEnumQualityIssues Dtmf = new("dtmf");

    public static readonly AnnotationEnumQualityIssues Latency = new("latency");

    public static readonly AnnotationEnumQualityIssues Owa = new("owa");

    public static readonly AnnotationEnumQualityIssues StaticNoise = new("static_noise");

    public TResult Match<TResult>(Func<TResult> onUnknownQualityIssue,
        Func<TResult> onNoQualityIssue,
        Func<TResult> onLowVolume,
        Func<TResult> onChoppyRobotic,
        Func<TResult> onEcho,
        Func<TResult> onDtmf,
        Func<TResult> onLatency,
        Func<TResult> onOwa,
        Func<TResult> onStaticNoise,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnknownQualityIssue => onUnknownQualityIssue(),
            _ when this == NoQualityIssue => onNoQualityIssue(),
            _ when this == LowVolume => onLowVolume(),
            _ when this == ChoppyRobotic => onChoppyRobotic(),
            _ when this == Echo => onEcho(),
            _ when this == Dtmf => onDtmf(),
            _ when this == Latency => onLatency(),
            _ when this == Owa => onOwa(),
            _ when this == StaticNoise => onStaticNoise(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknownQualityIssue,
        Action onNoQualityIssue,
        Action onLowVolume,
        Action onChoppyRobotic,
        Action onEcho,
        Action onDtmf,
        Action onLatency,
        Action onOwa,
        Action onStaticNoise,
        Action<string> otherwise)
    {
        if (this == UnknownQualityIssue) onUnknownQualityIssue();
        else if (this == NoQualityIssue) onNoQualityIssue();
        else if (this == LowVolume) onLowVolume();
        else if (this == ChoppyRobotic) onChoppyRobotic();
        else if (this == Echo) onEcho();
        else if (this == Dtmf) onDtmf();
        else if (this == Latency) onLatency();
        else if (this == Owa) onOwa();
        else if (this == StaticNoise) onStaticNoise();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The comparison operator used in the filter condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperator>))]
public sealed class ComparisonOperator : OpenStringEnum<ComparisonOperator>
{
    private ComparisonOperator(string value) : base(value)
    {
    }

    public static readonly ComparisonOperator Eq = new("EQ");

    public static readonly ComparisonOperator Ne = new("NE");

    public static readonly ComparisonOperator Le = new("LE");

    public static readonly ComparisonOperator Lt = new("LT");

    public static readonly ComparisonOperator Ge = new("GE");

    public static readonly ComparisonOperator Gt = new("GT");

    public static readonly ComparisonOperator Contains = new("CONTAINS");

    public static readonly ComparisonOperator NotContains = new("NOT_CONTAINS");

    public static readonly ComparisonOperator BeginsWith = new("BEGINS_WITH");

    public static readonly ComparisonOperator In = new("IN");

    public static readonly ComparisonOperator Between = new("BETWEEN");

    public TResult Match<TResult>(Func<TResult> onEq,
        Func<TResult> onNe,
        Func<TResult> onLe,
        Func<TResult> onLt,
        Func<TResult> onGe,
        Func<TResult> onGt,
        Func<TResult> onContains,
        Func<TResult> onNotContains,
        Func<TResult> onBeginsWith,
        Func<TResult> onIn,
        Func<TResult> onBetween,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eq => onEq(),
            _ when this == Ne => onNe(),
            _ when this == Le => onLe(),
            _ when this == Lt => onLt(),
            _ when this == Ge => onGe(),
            _ when this == Gt => onGt(),
            _ when this == Contains => onContains(),
            _ when this == NotContains => onNotContains(),
            _ when this == BeginsWith => onBeginsWith(),
            _ when this == In => onIn(),
            _ when this == Between => onBetween(),
            _ => otherwise(Value)
        };

    public void Match(Action onEq,
        Action onNe,
        Action onLe,
        Action onLt,
        Action onGe,
        Action onGt,
        Action onContains,
        Action onNotContains,
        Action onBeginsWith,
        Action onIn,
        Action onBetween,
        Action<string> otherwise)
    {
        if (this == Eq) onEq();
        else if (this == Ne) onNe();
        else if (this == Le) onLe();
        else if (this == Lt) onLt();
        else if (this == Ge) onGe();
        else if (this == Gt) onGt();
        else if (this == Contains) onContains();
        else if (this == NotContains) onNotContains();
        else if (this == BeginsWith) onBeginsWith();
        else if (this == In) onIn();
        else if (this == Between) onBetween();
        else otherwise(Value);
    }
}

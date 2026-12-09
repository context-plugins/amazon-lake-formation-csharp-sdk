using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The field to filter in the filter condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Field>))]
public sealed class Field : OpenStringEnum<Field>
{
    private Field(string value) : base(value)
    {
    }

    public static readonly Field ResourceArn = new("RESOURCE_ARN");

    public static readonly Field RoleArn = new("ROLE_ARN");

    public static readonly Field LastModified = new("LAST_MODIFIED");

    public TResult Match<TResult>(Func<TResult> onResourceArn,
        Func<TResult> onRoleArn,
        Func<TResult> onLastModified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceArn => onResourceArn(),
            _ when this == RoleArn => onRoleArn(),
            _ when this == LastModified => onLastModified(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceArn, Action onRoleArn, Action onLastModified, Action<string> otherwise)
    {
        if (this == ResourceArn) onResourceArn();
        else if (this == RoleArn) onRoleArn();
        else if (this == LastModified) onLastModified();
        else otherwise(Value);
    }
}

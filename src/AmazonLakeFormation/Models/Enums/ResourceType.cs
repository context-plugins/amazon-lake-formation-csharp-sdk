using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The resource type for which the LF-tag policy applies.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType Database = new("DATABASE");

    public static readonly ResourceType Table = new("TABLE");

    public TResult Match<TResult>(Func<TResult> onDatabase, Func<TResult> onTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Database => onDatabase(),
            _ when this == Table => onTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDatabase, Action onTable, Action<string> otherwise)
    {
        if (this == Database) onDatabase();
        else if (this == Table) onTable();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedPermissionType>))]
public sealed class SupportedPermissionType : OpenStringEnum<SupportedPermissionType>
{
    private SupportedPermissionType(string value) : base(value)
    {
    }

    public static readonly SupportedPermissionType ColumnPermission = new("COLUMN_PERMISSION");

    public static readonly SupportedPermissionType CellFilterPermission = new("CELL_FILTER_PERMISSION");

    public static readonly SupportedPermissionType NestedPermission = new("NESTED_PERMISSION");

    public static readonly SupportedPermissionType NestedCellPermission = new("NESTED_CELL_PERMISSION");

    public TResult Match<TResult>(Func<TResult> onColumnPermission,
        Func<TResult> onCellFilterPermission,
        Func<TResult> onNestedPermission,
        Func<TResult> onNestedCellPermission,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ColumnPermission => onColumnPermission(),
            _ when this == CellFilterPermission => onCellFilterPermission(),
            _ when this == NestedPermission => onNestedPermission(),
            _ when this == NestedCellPermission => onNestedCellPermission(),
            _ => otherwise(Value)
        };

    public void Match(Action onColumnPermission,
        Action onCellFilterPermission,
        Action onNestedPermission,
        Action onNestedCellPermission,
        Action<string> otherwise)
    {
        if (this == ColumnPermission) onColumnPermission();
        else if (this == CellFilterPermission) onCellFilterPermission();
        else if (this == NestedPermission) onNestedPermission();
        else if (this == NestedCellPermission) onNestedCellPermission();
        else otherwise(Value);
    }
}

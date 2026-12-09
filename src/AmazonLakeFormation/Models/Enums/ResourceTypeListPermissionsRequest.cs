using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// Specifies a resource type to filter the permissions returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeListPermissionsRequest>))]
public sealed class ResourceTypeListPermissionsRequest : OpenStringEnum<ResourceTypeListPermissionsRequest>
{
    private ResourceTypeListPermissionsRequest(string value) : base(value)
    {
    }

    public static readonly ResourceTypeListPermissionsRequest AnyResource = new("ANY_RESOURCE");

    public static readonly ResourceTypeListPermissionsRequest Catalog = new("CATALOG");

    public static readonly ResourceTypeListPermissionsRequest Database = new("DATABASE");

    public static readonly ResourceTypeListPermissionsRequest Table = new("TABLE");

    public static readonly ResourceTypeListPermissionsRequest DataLocation = new("DATA_LOCATION");

    public static readonly ResourceTypeListPermissionsRequest LfTag = new("LF_TAG");

    public static readonly ResourceTypeListPermissionsRequest LfTagPolicy = new("LF_TAG_POLICY");

    public static readonly ResourceTypeListPermissionsRequest LfTagPolicyDatabase = new("LF_TAG_POLICY_DATABASE");

    public static readonly ResourceTypeListPermissionsRequest LfTagPolicyTable = new("LF_TAG_POLICY_TABLE");

    public static readonly ResourceTypeListPermissionsRequest LfNamedTagExpression = new("LF_NAMED_TAG_EXPRESSION");

    public static readonly ResourceTypeListPermissionsRequest UserDefinedFunction = new("USER_DEFINED_FUNCTION");

    public TResult Match<TResult>(Func<TResult> onAnyResource,
        Func<TResult> onCatalog,
        Func<TResult> onDatabase,
        Func<TResult> onTable,
        Func<TResult> onDataLocation,
        Func<TResult> onLfTag,
        Func<TResult> onLfTagPolicy,
        Func<TResult> onLfTagPolicyDatabase,
        Func<TResult> onLfTagPolicyTable,
        Func<TResult> onLfNamedTagExpression,
        Func<TResult> onUserDefinedFunction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AnyResource => onAnyResource(),
            _ when this == Catalog => onCatalog(),
            _ when this == Database => onDatabase(),
            _ when this == Table => onTable(),
            _ when this == DataLocation => onDataLocation(),
            _ when this == LfTag => onLfTag(),
            _ when this == LfTagPolicy => onLfTagPolicy(),
            _ when this == LfTagPolicyDatabase => onLfTagPolicyDatabase(),
            _ when this == LfTagPolicyTable => onLfTagPolicyTable(),
            _ when this == LfNamedTagExpression => onLfNamedTagExpression(),
            _ when this == UserDefinedFunction => onUserDefinedFunction(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyResource,
        Action onCatalog,
        Action onDatabase,
        Action onTable,
        Action onDataLocation,
        Action onLfTag,
        Action onLfTagPolicy,
        Action onLfTagPolicyDatabase,
        Action onLfTagPolicyTable,
        Action onLfNamedTagExpression,
        Action onUserDefinedFunction,
        Action<string> otherwise)
    {
        if (this == AnyResource) onAnyResource();
        else if (this == Catalog) onCatalog();
        else if (this == Database) onDatabase();
        else if (this == Table) onTable();
        else if (this == DataLocation) onDataLocation();
        else if (this == LfTag) onLfTag();
        else if (this == LfTagPolicy) onLfTagPolicy();
        else if (this == LfTagPolicyDatabase) onLfTagPolicyDatabase();
        else if (this == LfTagPolicyTable) onLfTagPolicyTable();
        else if (this == LfNamedTagExpression) onLfNamedTagExpression();
        else if (this == UserDefinedFunction) onUserDefinedFunction();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Permission>))]
public sealed class Permission : OpenStringEnum<Permission>
{
    private Permission(string value) : base(value)
    {
    }

    public static readonly Permission All = new("ALL");

    public static readonly Permission Select = new("SELECT");

    public static readonly Permission Alter = new("ALTER");

    public static readonly Permission Drop = new("DROP");

    public static readonly Permission Delete = new("DELETE");

    public static readonly Permission Insert = new("INSERT");

    public static readonly Permission Describe = new("DESCRIBE");

    public static readonly Permission CreateDatabase = new("CREATE_DATABASE");

    public static readonly Permission CreateTable = new("CREATE_TABLE");

    public static readonly Permission DataLocationAccess = new("DATA_LOCATION_ACCESS");

    public static readonly Permission CreateLfTag = new("CREATE_LF_TAG");

    public static readonly Permission Associate = new("ASSOCIATE");

    public static readonly Permission GrantWithLfTagExpression = new("GRANT_WITH_LF_TAG_EXPRESSION");

    public static readonly Permission CreateLfTagExpression = new("CREATE_LF_TAG_EXPRESSION");

    public static readonly Permission CreateCatalog = new("CREATE_CATALOG");

    public static readonly Permission SuperUser = new("SUPER_USER");

    public static readonly Permission Execute = new("EXECUTE");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onSelect,
        Func<TResult> onAlter,
        Func<TResult> onDrop,
        Func<TResult> onDelete,
        Func<TResult> onInsert,
        Func<TResult> onDescribe,
        Func<TResult> onCreateDatabase,
        Func<TResult> onCreateTable,
        Func<TResult> onDataLocationAccess,
        Func<TResult> onCreateLfTag,
        Func<TResult> onAssociate,
        Func<TResult> onGrantWithLfTagExpression,
        Func<TResult> onCreateLfTagExpression,
        Func<TResult> onCreateCatalog,
        Func<TResult> onSuperUser,
        Func<TResult> onExecute,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Select => onSelect(),
            _ when this == Alter => onAlter(),
            _ when this == Drop => onDrop(),
            _ when this == Delete => onDelete(),
            _ when this == Insert => onInsert(),
            _ when this == Describe => onDescribe(),
            _ when this == CreateDatabase => onCreateDatabase(),
            _ when this == CreateTable => onCreateTable(),
            _ when this == DataLocationAccess => onDataLocationAccess(),
            _ when this == CreateLfTag => onCreateLfTag(),
            _ when this == Associate => onAssociate(),
            _ when this == GrantWithLfTagExpression => onGrantWithLfTagExpression(),
            _ when this == CreateLfTagExpression => onCreateLfTagExpression(),
            _ when this == CreateCatalog => onCreateCatalog(),
            _ when this == SuperUser => onSuperUser(),
            _ when this == Execute => onExecute(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onSelect,
        Action onAlter,
        Action onDrop,
        Action onDelete,
        Action onInsert,
        Action onDescribe,
        Action onCreateDatabase,
        Action onCreateTable,
        Action onDataLocationAccess,
        Action onCreateLfTag,
        Action onAssociate,
        Action onGrantWithLfTagExpression,
        Action onCreateLfTagExpression,
        Action onCreateCatalog,
        Action onSuperUser,
        Action onExecute,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Select) onSelect();
        else if (this == Alter) onAlter();
        else if (this == Drop) onDrop();
        else if (this == Delete) onDelete();
        else if (this == Insert) onInsert();
        else if (this == Describe) onDescribe();
        else if (this == CreateDatabase) onCreateDatabase();
        else if (this == CreateTable) onCreateTable();
        else if (this == DataLocationAccess) onDataLocationAccess();
        else if (this == CreateLfTag) onCreateLfTag();
        else if (this == Associate) onAssociate();
        else if (this == GrantWithLfTagExpression) onGrantWithLfTagExpression();
        else if (this == CreateLfTagExpression) onCreateLfTagExpression();
        else if (this == CreateCatalog) onCreateCatalog();
        else if (this == SuperUser) onSuperUser();
        else if (this == Execute) onExecute();
        else otherwise(Value);
    }
}

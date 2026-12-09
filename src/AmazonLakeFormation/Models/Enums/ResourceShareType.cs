using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// If resource share type is ALL, returns both in-account LF-tags and shared LF-tags that the requester has permission to view. If resource share type is FOREIGN, returns all share LF-tags that the requester can view. If no resource share type is passed, lists LF-tags in the given catalog ID that the requester has permission to view.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceShareType>))]
public sealed class ResourceShareType : OpenStringEnum<ResourceShareType>
{
    private ResourceShareType(string value) : base(value)
    {
    }

    public static readonly ResourceShareType Foreign = new("FOREIGN");

    public static readonly ResourceShareType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onForeign, Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Foreign => onForeign(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onForeign, Action onAll, Action<string> otherwise)
    {
        if (this == Foreign) onForeign();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}

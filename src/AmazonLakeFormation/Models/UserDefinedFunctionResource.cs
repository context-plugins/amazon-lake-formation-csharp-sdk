using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record UserDefinedFunctionResource
{
    /// <summary>
    /// The ID of the Data Catalog. By default, it's your account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The name of the database that contains the function.
    /// </summary>
    [JsonPropertyName("DatabaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the function. Exactly one of UserDefinedFunctionResource$Name or UserDefinedFunctionResource$UserDefinedFunctionWildcard is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserDefinedFunctionWildcard")]
    public IReadOnlyDictionary<string, JsonElement>? UserDefinedFunctionWildcard
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserDefinedFunctionResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && Name.ValueEquals(other.Name)
            && UserDefinedFunctionWildcard.ValueEquals(other.UserDefinedFunctionWildcard)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(DatabaseName);
        hash.AddValue(Name);
        hash.AddValue(UserDefinedFunctionWildcard);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record DataLakeSettings
{
    /// <summary>
    /// A list of Lake Formation principals. Supported principals are IAM users or IAM roles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataLakeAdmins")]
    public IReadOnlyList<DataLakePrincipal>? DataLakeAdmins { get; init; }

    /// <summary>
    /// A list of Lake Formation principals with only view access to the resources, without the ability to make changes. Supported principals are IAM users or IAM roles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadOnlyAdmins")]
    public IReadOnlyList<DataLakePrincipal>? ReadOnlyAdmins { get; init; }

    /// <summary>
    /// Specifies whether access control on newly created database is managed by Lake Formation permissions or exclusively by IAM permissions. A null value indicates access control by Lake Formation permissions. A value that assigns ALL to IAM_ALLOWED_PRINCIPALS indicates access control by IAM permissions. This is referred to as the setting "Use only IAM access control," and is for backward compatibility with the Glue permission model implemented by IAM permissions. The only permitted values are an empty array or an array that contains a single JSON object that grants ALL to IAM_ALLOWED_PRINCIPALS. Fo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDatabaseDefaultPermissions")]
    public IReadOnlyList<PrincipalPermissions>? CreateDatabaseDefaultPermissions { get; init; }

    /// <summary>
    /// Specifies whether access control on newly created table is managed by Lake Formation permissions or exclusively by IAM permissions. A null value indicates access control by Lake Formation permissions. A value that assigns ALL to IAM_ALLOWED_PRINCIPALS indicates access control by IAM permissions. This is referred to as the setting "Use only IAM access control," and is for backward compatibility with the Glue permission model implemented by IAM permissions. The only permitted values are an empty array or an array that contains a single JSON object that grants ALL to IAM_ALLOWED_PRINCIPALS. For m
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTableDefaultPermissions")]
    public IReadOnlyList<PrincipalPermissions>? CreateTableDefaultPermissions { get; init; }

    /// <summary>
    /// A key-value map that provides an additional configuration on your data lake. The following key-value pairs are supported: CROSS_ACCOUNT_VERSION - Accepted values are 1, 2, 3, 4, and 5. SET_SOURCE_IDENTITY - Accepted values are TRUE and FALSE. When set to TRUE, Lake Formation includes the IAM role identifier that was used to query in the S3 data event CloudTrail logs for s3:GetObject calls. For more information, see Tracking query engine IAM roles in S3 data events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of the resource-owning account IDs that the caller's account can use to share their user access details (user ARNs). The user ARNs can be logged in the resource owner's CloudTrail log. You may want to specify this property when you are in a high-trust boundary, such as the same team or company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedResourceOwners")]
    public IReadOnlyList<string>? TrustedResourceOwners { get; init; }

    /// <summary>
    /// Whether to allow Amazon EMR clusters to access data managed by Lake Formation. If true, you allow Amazon EMR clusters to access data in Amazon S3 locations that are registered with Lake Formation. If false or null, no Amazon EMR clusters will be able to access data in Amazon S3 locations that are registered with Lake Formation. For more information, see (Optional) Allow external data filtering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowExternalDataFiltering")]
    public bool? AllowExternalDataFiltering { get; init; }

    /// <summary>
    /// Whether to allow a third-party query engine to get data access credentials without session tags when a caller has full data access permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowFullTableExternalDataAccess")]
    public bool? AllowFullTableExternalDataAccess { get; init; }

    /// <summary>
    /// A list of the account IDs of Amazon Web Services accounts with Amazon EMR clusters that are to perform data filtering.&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalDataFilteringAllowList")]
    public IReadOnlyList<DataLakePrincipal>? ExternalDataFilteringAllowList { get; init; }

    /// <summary>
    /// Lake Formation relies on a privileged process secured by Amazon EMR or the third party integrator to tag the user's role while assuming it. Lake Formation will publish the acceptable key-value pair, for example key = "LakeFormationTrustedCaller" and value = "TRUE" and the third party integrator must properly tag the temporary security credentials that will be used to call Lake Formation's administrative APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizedSessionTagValueList")]
    public IReadOnlyList<string>? AuthorizedSessionTagValueList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataLakeSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataLakeAdmins.ValueEquals(other.DataLakeAdmins)
            && ReadOnlyAdmins.ValueEquals(other.ReadOnlyAdmins)
            && CreateDatabaseDefaultPermissions.ValueEquals(other.CreateDatabaseDefaultPermissions)
            && CreateTableDefaultPermissions.ValueEquals(other.CreateTableDefaultPermissions)
            && Parameters.ValueEquals(other.Parameters)
            && TrustedResourceOwners.ValueEquals(other.TrustedResourceOwners)
            && AllowExternalDataFiltering.ValueEquals(other.AllowExternalDataFiltering)
            && AllowFullTableExternalDataAccess.ValueEquals(other.AllowFullTableExternalDataAccess)
            && ExternalDataFilteringAllowList.ValueEquals(other.ExternalDataFilteringAllowList)
            && AuthorizedSessionTagValueList.ValueEquals(other.AuthorizedSessionTagValueList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataLakeAdmins);
        hash.AddValue(ReadOnlyAdmins);
        hash.AddValue(CreateDatabaseDefaultPermissions);
        hash.AddValue(CreateTableDefaultPermissions);
        hash.AddValue(Parameters);
        hash.AddValue(TrustedResourceOwners);
        hash.AddValue(AllowExternalDataFiltering);
        hash.AddValue(AllowFullTableExternalDataAccess);
        hash.AddValue(ExternalDataFilteringAllowList);
        hash.AddValue(AuthorizedSessionTagValueList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

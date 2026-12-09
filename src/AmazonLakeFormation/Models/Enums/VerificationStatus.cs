using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// Indicates whether the registered role has sufficient permissions to access registered Amazon S3 location. Verification Status can be one of the following: VERIFIED - Registered role has sufficient permissions to access registered Amazon S3 location. NOT_VERIFIED - Registered role does not have sufficient permissions to access registered Amazon S3 location. VERIFICATION_FAILED - Unable to verify if the registered role can access the registered Amazon S3 location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationStatus>))]
public sealed class VerificationStatus : OpenStringEnum<VerificationStatus>
{
    private VerificationStatus(string value) : base(value)
    {
    }

    public static readonly VerificationStatus Verified = new("VERIFIED");

    public static readonly VerificationStatus VerificationFailed = new("VERIFICATION_FAILED");

    public static readonly VerificationStatus NotVerified = new("NOT_VERIFIED");

    public TResult Match<TResult>(Func<TResult> onVerified,
        Func<TResult> onVerificationFailed,
        Func<TResult> onNotVerified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verified => onVerified(),
            _ when this == VerificationFailed => onVerificationFailed(),
            _ when this == NotVerified => onNotVerified(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerified, Action onVerificationFailed, Action onNotVerified, Action<string> otherwise)
    {
        if (this == Verified) onVerified();
        else if (this == VerificationFailed) onVerificationFailed();
        else if (this == NotVerified) onNotVerified();
        else otherwise(Value);
    }
}

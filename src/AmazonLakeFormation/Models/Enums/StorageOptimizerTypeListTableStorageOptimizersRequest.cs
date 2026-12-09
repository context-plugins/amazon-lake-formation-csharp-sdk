using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The specific type of storage optimizers to list. The supported value is compaction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageOptimizerTypeListTableStorageOptimizersRequest>))]
public sealed class StorageOptimizerTypeListTableStorageOptimizersRequest : OpenStringEnum<StorageOptimizerTypeListTableStorageOptimizersRequest>
{
    private StorageOptimizerTypeListTableStorageOptimizersRequest(string value) : base(value)
    {
    }

    public static readonly StorageOptimizerTypeListTableStorageOptimizersRequest Compaction = new("COMPACTION");

    public static readonly StorageOptimizerTypeListTableStorageOptimizersRequest GarbageCollection = new(
        "GARBAGE_COLLECTION");

    public static readonly StorageOptimizerTypeListTableStorageOptimizersRequest All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onCompaction,
        Func<TResult> onGarbageCollection,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compaction => onCompaction(),
            _ when this == GarbageCollection => onGarbageCollection(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompaction, Action onGarbageCollection, Action onAll, Action<string> otherwise)
    {
        if (this == Compaction) onCompaction();
        else if (this == GarbageCollection) onGarbageCollection();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}

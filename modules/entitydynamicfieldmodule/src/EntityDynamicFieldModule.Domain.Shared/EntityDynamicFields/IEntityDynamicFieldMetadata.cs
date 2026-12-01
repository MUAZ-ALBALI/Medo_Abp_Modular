using JetBrains.Annotations;
using System;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public interface IEntityDynamicFieldMetadata
{
    /// <summary>
    /// EntityDynamicField Id
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// EntityDynamicField DynamicFieldType
    /// </summary>
    [NotNull]
    string DynamicFieldType { get; }
    /// <summary>
    /// EntityDynamicField Code
    /// </summary>
    string Code { get; }

    /// <summary>
    /// EntityDynamicField Name
    /// </summary>
    [NotNull]
    string Name { get; }

    /// <summary>
    /// EntityDynamicField Description
    /// </summary>
    string InfoText { get; }

    /// <summary>
    /// EntityDynamicField ColumnSize
    /// </summary>
    int ColumnSize { get; }

    /// <summary>
    /// EntityDynamicField IsRequired
    /// </summary>
    bool IsRequired { get; }

    /// <summary>
    /// JSON serialized EntityDynamicField configurations.
    /// </summary>
    [CanBeNull]
    string Configurations { get; }

    /// <summary>
    /// EntityDynamicField Order
    /// </summary>
    int Order { get; }

    /// <summary>
    /// EntityDynamicField DynamicFieldOptions
    /// </summary>
    //List<DynamicFieldOption> DynamicFieldOptions { get; }
}
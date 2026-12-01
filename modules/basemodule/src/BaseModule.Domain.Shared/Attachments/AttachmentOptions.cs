using Core.EntityTypeDefinition;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp;

namespace BaseModule.Attachments;

public class AttachmentOptions : EntityTypeOptions<AttachmentTypeDefinition>
{
}

public class AttachmentTypeDefinition : EntityTypeDefinitionWithPolicy
{
    public AttachmentTypeDefinition(
        [NotNull] string name,
        [CanBeNull] string localizationKey,
        int order,
        bool storeOnHost,
        string acceptFiles, string allowedExtensions, int itemLimit, long sizeLimit,
        Type? settingProvider = null,
        IEnumerable<string>? getPolicies = null,
        IEnumerable<string>? createPolicies = null,
        IEnumerable<string>? updatePolicies = null,
        IEnumerable<string>? deletePolicies = null) : base(name, localizationKey, order, getPolicies, createPolicies, updatePolicies, deletePolicies)
    {
        StoreOnHost = storeOnHost;
        AcceptFiles = acceptFiles;
        if (allowedExtensions.Split(",", StringSplitOptions.RemoveEmptyEntries).Any(x => !x.StartsWith('.')))
            throw new BusinessException($"AllowedExtensions of the AttachmentTypeDefinition '{name}', must be comma separated and start with '.'");
        AllowedExtensions = allowedExtensions;
        ItemLimit = itemLimit;
        SizeLimit = sizeLimit;
        SettingProvider = settingProvider;
    }

    public bool StoreOnHost { get; set; }

    public string AcceptFiles { get; }
    public string AllowedExtensions { get; }
    public int ItemLimit { get; }
    public long SizeLimit { get; }

    public Type SettingProvider { get; }
}
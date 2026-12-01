using BaseModule.GetList;
using System.Collections.Generic;
using System.Linq;

namespace BaseModule.GetListDtos;

public class LookupDto<TKey>
{
    public TKey Id { get; set; }

    public string DisplayName { get; set; }

    public static LookupDto<TKey> MapFrom(Lookup<TKey> lookup)
    {
        if (lookup is null)
            return new LookupDto<TKey>();

        return new LookupDto<TKey> { Id = lookup.Id, DisplayName = lookup.DisplayName };
    }

    public static List<LookupDto<TKey>> MapFrom(List<Lookup<TKey>> lookups)
    {
        if (lookups is null)
            return [];

        return [.. lookups.Select(e => new LookupDto<TKey>() { Id = e.Id, DisplayName = e.DisplayName })];
    }
}

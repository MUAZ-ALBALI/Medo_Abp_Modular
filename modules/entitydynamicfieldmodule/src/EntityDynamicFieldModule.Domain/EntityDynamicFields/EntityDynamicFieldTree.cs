using System;
using System.Collections.Generic;
using System.Linq;

namespace EntityDynamicFieldModule.EntityDynamicFields;

/// <summary>
/// Helpers for the field tree (a Repeater field can contain other fields, including Repeaters).
/// Root fields have level 1, their children level 2, and so on.
/// </summary>
public static class EntityDynamicFieldTree
{
    /// <summary>
    /// Walks the tree depth first. Each entry has the field, its parent (null for roots) and its level (roots are 1).
    /// </summary>
    public static IEnumerable<(EntityDynamicField Field, EntityDynamicField Parent, int Level)> Flatten(IEnumerable<EntityDynamicField> roots)
    {
        var visited = new HashSet<Guid>();
        var stack = new Stack<(EntityDynamicField Field, EntityDynamicField Parent, int Level)>();

        foreach (var root in roots.Reverse())
            stack.Push((root, null, 1));

        while (stack.Count > 0)
        {
            var item = stack.Pop();
            if (!visited.Add(item.Field.Id))
                continue;

            yield return item;

            if (item.Field.Children is null)
                continue;

            foreach (var child in item.Field.Children.Reverse())
                stack.Push((child, item.Field, item.Level + 1));
        }
    }
}

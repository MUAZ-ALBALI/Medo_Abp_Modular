using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace BaseModule.Helpers;

public static class EnumsExtensions
{
    public static string GetDisplayName(this Enum enumValue)
    {
        if (enumValue == null)
        {
            return string.Empty;
        }
        return enumValue.GetType()
                   .GetMember(enumValue.ToString())
                   .FirstOrDefault()?
                   .GetCustomAttribute<DisplayAttribute>()?
                   .GetName() ?? enumValue.ToString();
    }

    public static string GetShortName(this Enum enumValue)
    {
        if (enumValue == null)
        {
            return string.Empty;
        }
        return enumValue.GetType()
                   .GetMember(enumValue.ToString())
                   .FirstOrDefault()?
                   .GetCustomAttribute<DisplayAttribute>()?
                   .GetShortName() ?? enumValue.ToString();
    }

    public static string GetDescriptionName(this Enum enumValue)
    {
        if (enumValue == null)
        {
            return string.Empty;
        }
        return enumValue.GetType()
                   .GetMember(enumValue.ToString())
                   .FirstOrDefault()?
                   .GetCustomAttribute<DisplayAttribute>()?
                   .GetDescription() ?? enumValue.ToString();
    }

    public static string GetPromptName(this Enum enumValue)
    {
        if (enumValue == null)
        {
            return string.Empty;
        }
        return enumValue.GetType()
                   .GetMember(enumValue.ToString())
                   .FirstOrDefault()?
                   .GetCustomAttribute<DisplayAttribute>()?
                   .GetPrompt() ?? enumValue.ToString();
    }

    public static string GetGroupName(this Enum enumValue)
    {
        if (enumValue == null)
        {
            return string.Empty;
        }
        return enumValue.GetType()
                   .GetMember(enumValue.ToString())
                   .FirstOrDefault()?
                   .GetCustomAttribute<DisplayAttribute>()?
                   .GetGroupName() ?? enumValue.ToString();
    }

    public static int GetOrder(this Enum enumValue)
    {
        if (enumValue == null)
        {
            return 0;
        }
        return enumValue.GetType()
                   .GetMember(enumValue.ToString())
                   .FirstOrDefault()?
                   .GetCustomAttribute<DisplayAttribute>()?
                   .GetOrder() ?? enumValue.GetHashCode();
    }

    public static List<T> GetListEnum<T>() where T : Enum
    {
        var enumType = typeof(T);
        if (!enumType.IsEnum)
        {
            throw new InvalidOperationException();
        }
        return [.. Enum.GetValues(enumType).Cast<T>()];
    }

    public static List<T> GetListEnumExclude<T>(params T[] excludeItems) where T : Enum
    {
        var enumType = typeof(T);
        if (!enumType.IsEnum)
        {
            throw new InvalidOperationException();
        }
        return [.. Enum.GetValues(enumType)
               .Cast<T>().WhereIf(!excludeItems.IsNullOrEmpty(), x => !excludeItems.Contains(x))];
    }

    public static bool TryGetEnumFromDisplayName<T>(string displayName, out T value) where T : struct, Enum
    {
        var type = typeof(T);

        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            var displayAttribute = field.GetCustomAttribute<DisplayAttribute>();
            if (displayAttribute != null && displayAttribute.Name == displayName)
            {
                value = (T)field.GetValue(null);
                return true;
            }
        }

        value = default;
        return false;
    }

    public static T GetFirst<T>() where T : struct, Enum
    {
        return Enum.GetValues<T>()[0];
    }
    public static (T? Previous, T? Next) GetPreviousAndNext<T>(this T value)
        where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        int index = Array.IndexOf(values, value);

        T? previous = index > 0 ? values[index - 1] : null;
        T? next = index < values.Length - 1 ? values[index + 1] : null;

        return (previous, next);
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BaseModule.Helpers;

public class ListEnumConverter<T> : JsonConverter<List<T>> where T : Enum
{
    public override List<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var enumValues = new List<T>();

        if (reader.TokenType == JsonTokenType.StartArray)
        {
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                    break;

                if (reader.TokenType == JsonTokenType.String)
                {
                    var enumValue = (T)Enum.Parse(typeof(T), reader.GetString());
                    enumValues.Add(enumValue);
                }
            }
        }

        return enumValues;
    }

    public override void Write(Utf8JsonWriter writer, List<T> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var enumValue in value)
        {
            writer.WriteStringValue(enumValue.ToString());
        }
        writer.WriteEndArray();
    }
}

public class ListEnumConverter : JsonConverter<IList>
{
    public override bool CanConvert(Type typeToConvert)
    {
        if (!typeToConvert.IsGenericType)
            return false;

        var genericType = typeToConvert.GetGenericTypeDefinition();
        return genericType == typeof(List<>) && typeToConvert.GetGenericArguments()[0].IsEnum;
    }

    public override IList Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var enumType = typeToConvert.GetGenericArguments()[0];
        var enumValues = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(enumType));

        if (reader.TokenType == JsonTokenType.StartArray)
        {
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                    break;

                if (reader.TokenType == JsonTokenType.String)
                {
                    var enumValue = Enum.Parse(enumType, reader.GetString(), ignoreCase: true);
                    enumValues.Add(enumValue);
                }
            }
        }

        return enumValues;
    }

    public override void Write(Utf8JsonWriter writer, IList value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var enumValue in value)
        {
            writer.WriteStringValue(enumValue.ToString());
        }
        writer.WriteEndArray();
    }
}

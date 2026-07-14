using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace test_game.Serialization.JsonConverters;

internal sealed class Vector2JsonConverter : JsonConverter<Vector2>
{
    public override Vector2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException();
        }
        float x = 0;
        float y = 0;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                return new Vector2(x, y);
            }
            
            string prop = reader.GetString()!;
            reader.Read();
            if (prop.ToLower() == "x")
            {
                x = reader.GetSingle();
            }
            else if (prop.ToLower() == "y")
            {
                y = reader.GetSingle();
            }
        }

        throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, Vector2 value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("x", value.X);
        writer.WriteNumber("y", value.Y);
        writer.WriteEndObject();
    }
}
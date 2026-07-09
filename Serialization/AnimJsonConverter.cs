using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using test_game.Graphics;

namespace test_game.Serialization;

#nullable enable

public sealed class AnimJsonConverter : JsonConverter<AnimationController>
{
    public override AnimationController Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }

    public override void Write(Utf8JsonWriter writer, AnimationController value, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }

    public record Anim(Vector2 Pivot, Grid Grid, Dictionary<string, Clip> Clips);

    public record Grid(int CellWidth, int CellHeight);

    public record Clip(int[] Frames, int? FPS, bool Loop);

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

    internal sealed class FrameListJsonConverter : JsonConverter<int[]>
    {
        public override int[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                ReadOnlySpan<char> str = reader.GetString().AsSpan();
                int dash = str.IndexOf('-');
                int lo = int.Parse(str[..dash]);
                int hi = int.Parse(str[(dash + 1)..]);
                int[] arr = new int[hi - lo + 1];
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] = lo + i;
                }
                return arr;
            }
            return JsonSerializer.Deserialize<int[]>(ref reader, options)!;
        }

        public override void Write(Utf8JsonWriter writer, int[] value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
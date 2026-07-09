using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.Xna.Framework.Content;

using test_game.Graphics;

namespace test_game.Serialization;

#nullable enable

public sealed class AnimationLoader
{
    private readonly ContentManager _contentManager;
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new Vector2JsonConverter() },
    };

    public AnimationLoader(ContentManager contentManager)
    {
        _contentManager = contentManager ?? throw new ArgumentNullException(nameof(contentManager));
    }

    public AnimationController Load(string textureIdentifier, string animFilePath)
    {
        Texture2D tx = _contentManager.Load<Texture2D>(textureIdentifier);
        string json = File.ReadAllText(animFilePath);
        Anim anim = JsonSerializer.Deserialize<Anim>(json, _options)!;
        
        SpriteAtlas atlas = new(tx, anim.Grid.CellWidth, anim.Grid.CellHeight);

        Dictionary<string, Animation> animations = anim
            .Clips
            .Select(kv => new KeyValuePair<string, Animation>(kv.Key, new Animation(kv.Value.Frames, kv.Value.FPS, kv.Value.Loop)))
            .ToDictionary();

        return new AnimationController(atlas, animations);
    }

    #region Data-Transfer Objects
    
    public record Anim([property: JsonConverter(typeof(Vector2JsonConverter))] Vector2 Pivot, Grid Grid, Dictionary<string, Clip> Clips);
    public record Grid(int CellWidth, int CellHeight);
    public record Clip([property: JsonConverter(typeof(FrameListJsonConverter))] int[] Frames, int FPS, bool Loop);
    
    #endregion

    #region Json Converters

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

    #endregion

}
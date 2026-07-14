using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.Xna.Framework.Content;

using test_game.Graphics;
using test_game.Serialization.JsonConverters;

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
}
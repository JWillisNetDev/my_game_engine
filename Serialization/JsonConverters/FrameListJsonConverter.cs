using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace test_game.Serialization.JsonConverters;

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
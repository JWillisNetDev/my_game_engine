using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tests.Serialization;

static class JsonConverterTestHarness
{
    private static JsonSerializerOptions Bare { get; } = new();
    
    public static T? Read<T>(JsonConverter<T> converter, string json)
    {
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json));
        reader.Read();
        return converter.Read(ref reader, typeof(T), Bare);
    }

    public static string Write<T>(JsonConverter<T> converter, T value)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            converter.Write(writer, value, Bare);
        }
        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}

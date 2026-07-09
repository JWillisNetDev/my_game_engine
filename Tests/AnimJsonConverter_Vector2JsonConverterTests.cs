using System.Numerics;
using System.Text.Json.Serialization;

using test_game.Serialization;

namespace Tests;

public class AnimJsonConverter_Vector2JsonConverterTests
{
    private AnimJsonConverter.Vector2JsonConverter CreateSystem() => new();

    [Fact]
    public void ConvertsJsonToVector2()
    {
        var system = CreateSystem();

        Assert.Equal(
            new Vector2(16, 32),
            JsonConverterTestHarness.Read(system, @"{""x"":16,""y"":32}")
        );
    }

    [Fact]
    public void ConvertsVector2ToJson()
    {
        var system = CreateSystem();

        Assert.Equal(
            @"{""x"":16,""y"":32}",
            JsonConverterTestHarness.Write(system, new Vector2(16, 32))
        );
    }
}

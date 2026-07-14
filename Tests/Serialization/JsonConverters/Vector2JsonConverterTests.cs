using Microsoft.Xna.Framework;

using test_game.Serialization.JsonConverters;

namespace Tests.Serialization.JsonConverters;

public class Vector2JsonConverterTests
{
    private Vector2JsonConverter CreateSystem() => new();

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

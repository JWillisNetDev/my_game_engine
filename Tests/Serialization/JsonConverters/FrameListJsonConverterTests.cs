using test_game.Serialization.JsonConverters;

namespace Tests.Serialization.JsonConverters;

public class FrameListJsonConverterTests
{
    private FrameListJsonConverter CreateSystem() => new();

    [Fact]
    public void ConvertsJsonArrayToList()
    {
        var system = CreateSystem();

        Assert.Equal(
            [1, 2, 3],
            JsonConverterTestHarness.Read(system, "[1,2,3]")!
        );
    }

    [Fact]
    public void ConvertsJsonRangeToList()
    {
        var system = CreateSystem();

        Assert.Equal(
            [1, 2, 3, 4, 5],
            JsonConverterTestHarness.Read(system, "\"1-5\"")!
        );
    }

    [Fact]
    public void ConvertsListToJsonArray()
    {
        var system = CreateSystem();

        Assert.Equal(
            @"[1,2,3]",
            JsonConverterTestHarness.Write(system, [1, 2, 3])
        );
    }
}

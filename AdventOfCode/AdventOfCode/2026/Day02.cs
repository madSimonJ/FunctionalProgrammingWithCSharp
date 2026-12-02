namespace AdventOfCode._2026;

public static class Day02Solution
{
    private readonly record struct RobotState(int CurrentColour, long Total);

    private static int ColourIndex(char colour) =>
        "roygbv".IndexOf(colour);

    private static RobotState CalculateDistance(string input) =>
        input.Select(ColourIndex)
        .Aggregate(new RobotState(0, 0),
            (acc, x) =>
                acc with
                {
                    CurrentColour = x,
                    Total = acc.Total + (x - acc.CurrentColour + 5) % 6 + 1
                });

    public static long CalculateAnswer1(string input) =>
        CalculateDistance(input.Trim()).Total;

    public static string Rearrange(string program) =>
        program.OrderBy(x => (6 - ColourIndex(x)) % 6)
        .Map(x => new string([.. x]));

    public static long CalculateAnswer2(string input) =>
        Rearrange(input.Trim()).Map(CalculateDistance).Total;
}

public class Day02_Tests
{
    [Theory]
    [InlineData("o", 1)]
    [InlineData("ob", 4)]
    [InlineData("obb", 10)]
    [InlineData("obbv", 11)]
    [InlineData("obbvb", 16)]
    public void Day02_Test01_RunningTotals(string program, long expected)
    {
        var answer = Day02Solution.CalculateAnswer1(program);

        answer.Should().Be(expected);
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Day02_Test02_ExampleAnswers(string program, long expected)
    {
        var answer = Day02Solution.CalculateAnswer1(program);

        answer.Should().Be(expected);
    }

    [Fact]
    public void Day02_Part01()
    {
        var input = File.ReadAllText("./2026/Day02Input.txt");
        var answer = Day02Solution.CalculateAnswer1(input);

        answer.Should().Be(3697L);
    }

    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]
    public void Day02_Test03_Rearrange(string program, string expected)
    {
        var rearranged = Day02Solution.Rearrange(program);

        rearranged.Should().Be(expected);
    }

    [Theory]
    [InlineData("rrbbyy", 32)]
    [InlineData("rvvvbg", 33)]
    public void Day02_Test04_RearrangedProgramDistances(string rearranged, long expected)
    {
        var answer = Day02Solution.CalculateAnswer1(rearranged);

        answer.Should().Be(expected);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Day02_Test05_ExampleAnswers2(string program, long expected)
    {
        var answer = Day02Solution.CalculateAnswer2(program);

        answer.Should().Be(expected);
    }

    [Fact]
    public void Day02_Part02()
    {
        var input = File.ReadAllText("./2026/Day02Input.txt");
        var answer = Day02Solution.CalculateAnswer2(input);

        answer.Should().Be(6109L);
    }
}

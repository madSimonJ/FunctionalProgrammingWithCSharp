using IdSelector = System.Func<System.Collections.Generic.IEnumerable<int>, int, System.Collections.Generic.IEnumerable<int>>;

namespace AdventOfCode._2026;

public static class Day01Solution
{
    public static IEnumerable<int> ParseIds(string input) =>
        input.SplitByNewline(int.Parse);

    private static IEnumerable<int> IdsRankedBy(IEnumerable<int> ids, int howMany, Func<int, int> rankOfCount) =>
        [.. ids.CountBy(x => x).OrderBy(x => rankOfCount(x.Value)).Take(howMany).Select(x => x.Key)];

    public static IEnumerable<int> MostCommonIds(IEnumerable<int> ids, int howMany) =>
        IdsRankedBy(ids, howMany, count => -count);

    public static IEnumerable<int> LeastCommonIds(IEnumerable<int> ids, int howMany) =>
        IdsRankedBy(ids, howMany, count => count);

    private static long CalculateAnswer(string input, IdSelector selectIds) =>
        input
        .Map(ParseIds)
        .Map(x => selectIds(x, 3))
        .Select(x => (long)x)
        .Product();

    public static long CalculateAnswer1(string input) =>
        CalculateAnswer(input, MostCommonIds);

    public static long CalculateAnswer2(string input) =>
        CalculateAnswer(input, LeastCommonIds);
}

public class Day01_Tests
{
    private const string ExampleInput = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";

    [Fact]
    public void Day01_Test01_ParsesEveryId()
    {
        var parsed = Day01Solution.ParseIds(ExampleInput);

        parsed.Should().Equal(
            57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43,
            76, 43, 78, 57, 45, 57, 76, 43, 43, 76);
    }

    [Fact]
    public void Day01_Test02_FindsTheThreeMostCommonIds()
    {
        var mostCommon = Day01Solution.MostCommonIds(Day01Solution.ParseIds(ExampleInput), 3);

        mostCommon.Should().BeEquivalentTo([76, 57, 43]);
    }

    [Fact]
    public void Day01_Test03_ExampleAnswer()
    {
        var answer = Day01Solution.CalculateAnswer1(ExampleInput);

        answer.Should().Be(186276);
    }

    [Fact]
    public void Day01_Part01()
    {
        var input = File.ReadAllText("./2026/Day01Input.txt");
        var answer = Day01Solution.CalculateAnswer1(input);

        answer.Should().Be(134626765L);
    }

    [Fact]
    public void Day01_Test04_FindsTheThreeLeastCommonIds()
    {
        var leastCommon = Day01Solution.LeastCommonIds(Day01Solution.ParseIds(ExampleInput), 3);

        leastCommon.Should().BeEquivalentTo([45, 78, 55]);
    }

    [Fact]
    public void Day01_Test05_ExampleAnswer2()
    {
        var answer = Day01Solution.CalculateAnswer2(ExampleInput);

        answer.Should().Be(193050);
    }

    [Fact]
    public void Day01_Part02()
    {
        var input = File.ReadAllText("./2026/Day01Input.txt");
        var answer = Day01Solution.CalculateAnswer2(input);

        answer.Should().Be(220355787);
    }
}

namespace AdventOfCode._2026;

public static class Day03Solution
{
    private static long CountSquares(
        string input,
        bool straightAlignedSquaresOnly,
        Func<Point, Point, int, bool> isPossibleSquare)
    {
        var grid = Grid2D.Parse(input);
        var trees = grid.FindAll('#').ToArray();
        bool IsTree(Point p) => grid.GetOrDefault(p, '.') == '#';

        return trees
            .AsParallel()
            .SelectMany((a, i) => trees
                .Skip(i + 1)
                .TakeWhile(b => isPossibleSquare(a, b, grid.Width))
                .Where(b => straightAlignedSquaresOnly || b.X > a.X)
                .Select(b => (a, b)))
            .Select(x => (x.a, x.b, SquareSideVector: (x.b - x.a).RotateAntiClockwise()))
            .Count(x => IsTree(x.b + x.SquareSideVector) && IsTree(x.a + x.SquareSideVector));
    }

    public static long CalculateAnswer1(string input) =>
        CountSquares(input,true,
            isPossibleSquare: (a, b, _) => b.Y == a.Y);

    public static long CalculateAnswer2(string input) =>
        CountSquares(input, false,
            isPossibleSquare: (a, b, width) => b.Y - a.Y < width - a.X);
}

public class Day03_Tests
{
    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", 1)]
    [InlineData(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [InlineData(".....\n.....\n.##..\n.##..\n.....", 1)]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    public void Day03_Test01_MapsWithOneSquare(string map, long expected)
    {
        var answer = Day03Solution.CalculateAnswer1(map);

        answer.Should().Be(expected);
    }

    [Theory]
    [InlineData("#..#\n.##.\n.##.\n#..#", 2)]
    [InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [InlineData("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [InlineData(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    public void Day03_Test02_MapsWithTwoSquares(string map, long expected)
    {
        var answer = Day03Solution.CalculateAnswer1(map);

        answer.Should().Be(expected);
    }

    [Theory]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [InlineData("#####\n#####\n#####\n#####\n#####", 30)]
    public void Day03_Test03_MapsWithManySquares(string map, long expected)
    {
        var answer = Day03Solution.CalculateAnswer1(map);

        answer.Should().Be(expected);
    }

    [Fact]
    public void Day03_Part01()
    {
        var input = File.ReadAllText("./2026/Day03Input.txt");
        var answer = Day03Solution.CalculateAnswer1(input);

        answer.Should().Be(343L);
    }

    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", 1)]
    [InlineData(".#...\n....#\n.....\n#....\n...#.", 1)]
    [InlineData("..#..\n.....\n#...#\n.....\n..#..", 1)]
    [InlineData("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 1)]
    public void Day03_Test04_RotatedMapsWithOneSquare(string map, long expected)
    {
        var answer = Day03Solution.CalculateAnswer2(map);

        answer.Should().Be(expected);
    }

    [Theory]
    [InlineData("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)]
    [InlineData("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", 6)]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 5)]
    [InlineData("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)]
    public void Day03_Test05_RotatedMapsWithManySquares(string map, long expected)
    {
        var answer = Day03Solution.CalculateAnswer2(map);

        answer.Should().Be(expected);
    }

    [Fact]
    public void Day03_Part02()
    {
        var input = File.ReadAllText("./2026/Day03Input.txt");
        var answer = Day03Solution.CalculateAnswer2(input);

        answer.Should().Be(1413L);
    }
}

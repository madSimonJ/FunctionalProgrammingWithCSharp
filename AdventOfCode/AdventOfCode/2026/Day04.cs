namespace AdventOfCode._2026;

public static class Day04Solution
{
    private static int DivideRoundingUp(int dividend, int divisor) =>
        (dividend + divisor - 1) / divisor;

    private static int NumberOfRowsInColumn(string barcode, int length, int columnIndex) =>
        DivideRoundingUp(barcode.Length - columnIndex, length);

    private static IEnumerable<char> GetColumnOfLettersFromBarcode(string barcode, int length, int columnIndex) =>
        Enumerable.Range(0, NumberOfRowsInColumn(barcode, length, columnIndex))
            .Select(rowIndex => barcode[columnIndex + rowIndex * length]);

    private static bool CheckForRepeatedPattern(string barcode, int length) =>
        Enumerable.Range(0, length)
            .Select(columnIndex => GetColumnOfLettersFromBarcode(barcode, length, columnIndex))
            .All(column => !column.Where(colour => colour != '?').Distinct().Skip(1).Any());

    public static int MinimumInstructions(string barcode) =>
        Enumerable.Range(1, barcode.Length)
            .First(length => CheckForRepeatedPattern(barcode, length));

    public static long CalculateAnswer1(string input) =>
        input.SplitByNewline()
        .Sum(MinimumInstructions);

    public static long CalculateAnswer2(string input) =>
        input.ReplaceLineEndings("")
        .Map(MinimumInstructions);
}

public class Day04_Tests
{
    private const string ExampleInput = @"rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???";

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void Day04_Test01_MinimumInstructions(string barcode, int expected)
    {
        var answer = Day04Solution.MinimumInstructions(barcode);

        answer.Should().Be(expected);
    }

    [Fact]
    public void Day04_Test02_ExampleAnswer()
    {
        var answer = Day04Solution.CalculateAnswer1(ExampleInput);

        answer.Should().Be(16);
    }

    [Fact]
    public void Day04_Part01()
    {
        var input = File.ReadAllText("./2026/Day04Input.txt");
        var answer = Day04Solution.CalculateAnswer1(input);

        answer.Should().Be(8148L);
    }

    private const string ExampleInput2 = @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r";

    [Fact]
    public void Day04_Test03_JoinedBarcodeNeedsSixteenInstructions()
    {
        var answer = Day04Solution.MinimumInstructions(
            "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r");

        answer.Should().Be(16);
    }

    [Fact]
    public void Day04_Test04_ExampleAnswer2()
    {
        var answer = Day04Solution.CalculateAnswer2(ExampleInput2);

        answer.Should().Be(16);
    }

    [Fact]
    public void Day04_Part02()
    {
        var input = File.ReadAllText("./2026/Day04Input.txt");
        var answer = Day04Solution.CalculateAnswer2(input);

        answer.Should().Be(1705L);
    }
}

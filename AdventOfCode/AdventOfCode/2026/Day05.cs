using System.Collections.Immutable;

namespace AdventOfCode._2026;

public static class Day05Solution
{
    public static Func<string, string> AppendDigit(int digit) => display => display == "0" ? digit.ToString() : display + digit.ToString();
    public static Func<string, string> MultiplyBy(int factor) => display => (long.Parse(display) * factor).ToString();
    public static Func<string, string> DivideBy(int divisor) => display => (long.Parse(display) / divisor).ToString();
    public static Func<string, string> ReplaceDigit(char oldDigit, char newDigit) => display => display.Replace(oldDigit, newDigit);
    public static Func<string, string> Octal() => display => Convert.ToString(long.Parse(display), 8);
    public static Func<string, string> Backspace() => display => display.Length > 1 ? display[..^1] : "0";

    public static Func<string, string> ParseButton(string buttonText) =>
        buttonText switch
        {
            "[bksp]" => Backspace(),
            "[oct]" => Octal(),
            ['[', '*', .. var factor, ']'] => MultiplyBy(int.Parse(factor)),
            ['[', '/', .. var divisor, ']'] => DivideBy(int.Parse(divisor)),
            ['[', var oldDigit, '-', '>', var newDigit, ']'] => ReplaceDigit(oldDigit, newDigit),
            ['[', var digit, ']'] => AppendDigit(digit - '0')
        };

    public static Func<string, string> MaxFourDigitsGateway(Func<string, string> button) =>
        display => button(display).Map(newDisplay => newDisplay.Length > 4 ? display : newDisplay);

    public static long CalculateAnswer1(string input)
    {
        var buttonTexts = input.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var buttonFunctions = buttonTexts.Select(ParseButton);
        var buttonCombinations =
            from one in buttonFunctions
            from two in buttonFunctions
            from three in buttonFunctions
            select (One: one, Two: two, Three: three);

        var buttonResults = buttonCombinations.Select(combination =>
            "0"
            .Map(combination.One)
            .Map(combination.Two)
            .Map(combination.Three)
        ).Distinct();

        return buttonResults.Sum(long.Parse);
    }

    public static ImmutableHashSet<string> PressEveryButton(IEnumerable<Func<string, string>> buttons, ImmutableHashSet<string> allValuesFoundSoFar, ImmutableHashSet<string> valuesFromLastRound)
    {
        var newValues =
            from valueOnDisplay in valuesFromLastRound
            from buttonToPress in buttons
            select buttonToPress(valueOnDisplay);

        return newValues.ToImmutableHashSet().Except(allValuesFoundSoFar);
    }

    public static long CalculateAnswer2(string input)
    {
        var buttonTexts = input.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var buttonFunctions = buttonTexts.Select(ParseButton).Select(MaxFourDigitsGateway).ToArray();
        var state = (
            AllValuesFoundSoFar: ImmutableHashSet<string>.Empty,
            NewValuesThisRound: ImmutableHashSet.Create("0")
        );

        var (AllValuesFoundSoFar, NewValuesThisRound) = state.IterateUntil(
           currentState => currentState.NewValuesThisRound.IsEmpty,
           currentState => currentState.AllValuesFoundSoFar
                .Union(currentState.NewValuesThisRound)
                .Map(allValuesFoundSoFar => (
                    AllValuesFoundSoFar: allValuesFoundSoFar,
                    NewValuesThisRound: PressEveryButton(buttonFunctions, allValuesFoundSoFar, currentState.NewValuesThisRound)
                ))
        );

        return AllValuesFoundSoFar.Sum(long.Parse);
    }
}

public class Day05_Tests
{
    private const string ExampleInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    [Theory]
    [InlineData("[3]", "0", "3")]
    [InlineData("[3]", "3", "33")]
    [InlineData("[6]", "12", "126")]
    [InlineData("[9]", "0", "9")]
    [InlineData("[*9]", "9", "81")]
    [InlineData("[*8]", "7", "56")]
    [InlineData("[*11]", "123", "1353")]
    [InlineData("[*11]", "0", "0")]
    [InlineData("[/2]", "9", "4")]
    [InlineData("[/3]", "10", "3")]
    [InlineData("[/7]", "118", "16")]
    [InlineData("[/12]", "100", "8")]
    [InlineData("[1->9]", "81", "89")]
    [InlineData("[1->8]", "101", "808")]
    [InlineData("[0->4]", "100", "144")]
    [InlineData("[0->8]", "0", "8")]
    [InlineData("[1->9]", "222", "222")]
    [InlineData("[oct]", "9", "11")]
    [InlineData("[oct]", "123", "173")]
    [InlineData("[oct]", "173", "255")]
    [InlineData("[oct]", "0", "0")]
    [InlineData("[bksp]", "26", "2")]
    [InlineData("[bksp]", "2", "0")]
    [InlineData("[bksp]", "0", "0")]
    public void Day05_Test03_ParsedButtonTransformsTheDisplay(string buttonText, string display, string expectedDisplay)
    {
        var pressButton = Day05Solution.ParseButton(buttonText);

        pressButton(display).Should().Be(expectedDisplay);
    }

    [Fact]
    public void Day05_Test02_ExampleAnswer()
    {
        var answer = Day05Solution.CalculateAnswer1(ExampleInput);

        answer.Should().Be(4268L);
    }

    [Fact]
    public void Day05_Part01()
    {
        var input = File.ReadAllText("./2026/Day05Input.txt");
        var answer = Day05Solution.CalculateAnswer1(input);

        answer.Should().Be(27797L);
    }

    [Theory]
    [InlineData("[*2]", "4096", "8192")]
    [InlineData("[*2]", "8192", "8192")]
    [InlineData("[9]", "999", "9999")]
    [InlineData("[9]", "9999", "9999")]
    [InlineData("[oct]", "4096", "4096")]
    public void Day05_Test06_ButtonDoesNothingBeyondFourDigits(string buttonText, string display, string expectedDisplay)
    {
        var pressButton = Day05Solution.MaxFourDigitsGateway(Day05Solution.ParseButton(buttonText));

        pressButton(display).Should().Be(expectedDisplay);
    }

    [Fact]
    public void Day05_Test05_ExampleAnswer2()
    {
        var answer = Day05Solution.CalculateAnswer2(ExampleInput);

        answer.Should().Be(35332647L);
    }

    [Fact]
    public void Day05_Part02()
    {
        var input = File.ReadAllText("./2026/Day05Input.txt");
        var answer = Day05Solution.CalculateAnswer2(input);

        answer.Should().Be(37974037L);
    }
}

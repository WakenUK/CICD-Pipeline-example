using Calc;

namespace Calc.Tests;

// Integration tests: text goes in, text comes out, exercising parsing,
// calculation and formatting together.
public class CommandRunnerIntegrationTests
{
    [Theory]
    [InlineData("add 2 3", "5")]
    [InlineData("div 7 2", "3.5")]
    [InlineData("pow 3 2", "9")]
    public void Run_ValidCommands(string input, string expected) =>
        Assert.Equal(expected, CommandRunner.Run(input));

    [Fact] public void Run_DivideByZero_ReturnsError() =>
        Assert.StartsWith("error", CommandRunner.Run("div 1 0"));

    [Fact] public void Run_UnknownOperation_ReturnsError() =>
        Assert.StartsWith("error", CommandRunner.Run("mod 1 2"));

    [Fact] public void Run_BadInput_ReturnsError() =>
        Assert.StartsWith("error", CommandRunner.Run("add two three"));
}

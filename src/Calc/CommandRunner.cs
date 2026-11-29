using System.Globalization;

namespace Calc;

public static class CommandRunner
{
    public static string Run(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3) return "error: expected '<op> <a> <b>'";

        if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var a) ||
            !double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var b))
            return "error: numbers required";

        try
        {
            double result = parts[0] switch
            {
                "add" => Calculator.Add(a, b),
                "sub" => Calculator.Subtract(a, b),
                "mul" => Calculator.Multiply(a, b),
                "div" => Calculator.Divide(a, b),
                "pow" => Calculator.Power(a, b),
                _ => throw new ArgumentException($"unknown operation '{parts[0]}'")
            };
            return result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is DivideByZeroException or ArgumentException)
        {
            return $"error: {ex.Message}";
        }
    }
}

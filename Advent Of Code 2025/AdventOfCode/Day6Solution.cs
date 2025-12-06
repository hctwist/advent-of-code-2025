using AdventOfCode.Framework.Solutions;
using AdventOfCode.Framework.Tools;

namespace AdventOfCode;

[Solution(Day = 6)]
internal class Day6Solution : ISolution
{
    /// <inheritdoc />
    public string SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var operations = input.Lines[^1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(o => ParseOperation(o.Single())).ToList();

        var totals = operations.Select(o => o.Identity).ToList();

        for (var i = 0; i < input.Lines.Count - 1; i++)
        {
            var split = input.Lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (var j = 0; j < split.Length; j++)
            {
                var number = long.Parse(split[j]);
                totals[j] = operations[j].Perform(totals[j], number);
            }
        }

        return totals.Sum().ToString();
    }

    /// <inheritdoc />
    public string SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var matrix = input.Matrix;

        var grandTotal = 0L;

        var column = 0;

        while (column < matrix.Columns)
        {
            grandTotal += CalculateCephalopodTotal(matrix, ref column);
            column++;
        }

        return grandTotal.ToString();
    }

    private static long CalculateCephalopodTotal(IReadOnlyMatrix<char> matrix, ref int column)
    {
        var operation = ParseOperation(matrix[matrix.Rows - 1, column]);

        var total = operation.Identity;

        while (column < matrix.Columns)
        {
            var number = (long?)null;

            for (var i = 0; i < matrix.Rows - 1; i++)
            {
                var digitCell = matrix[i, column];

                if (digitCell == ' ')
                {
                    continue;
                }

                var digit = digitCell - '0';

                number ??= 0;
                number = number * 10 + digit;
            }

            if (number is not long n)
            {
                break;
            }

            total = operation.Perform(total, n);
            column++;
        }

        return total;
    }

    private static IOperation ParseOperation(char input)
    {
        return input switch
        {
            '*' => new MultiplicationOperation(),
            '+' => new AdditionOperation(),
            _ => throw new ArgumentOutOfRangeException(nameof(input), input, null)
        };
    }

    private interface IOperation
    {
        long Identity { get; }

        long Perform(long left, long right);
    }

    private class AdditionOperation : IOperation
    {
        /// <inheritdoc />
        public long Identity => 0;

        /// <inheritdoc />
        public long Perform(long left, long right)
        {
            return left + right;
        }
    }

    private class MultiplicationOperation : IOperation
    {
        /// <inheritdoc />
        public long Identity => 1;

        /// <inheritdoc />
        public long Perform(long left, long right)
        {
            return left * right;
        }
    }
}
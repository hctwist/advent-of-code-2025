using AdventOfCode.Framework.Solutions;
using AdventOfCode.Framework.Tools;

namespace AdventOfCode;

[Solution(Day = 4)]
internal class Day4Solution : ISolution
{
    /// <inheritdoc />
    public string SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var locations = ParseLocations(input.Matrix);

        return locations
            .Where(c => c == Location.Paper)
            .Count(c => c.Adjacent8().Count(a => a == Location.Paper) < 4)
            .ToString();
    }

    /// <inheritdoc />
    public string SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var matrix = ParseLocations(input.Matrix).ToMatrix();

        var total = 0;

        while (true)
        {
            var removed = false;

            foreach (var cell in matrix)
            {
                if (cell != Location.Paper)
                {
                    continue;
                }

                if (cell.Adjacent8().Count(a => a == Location.Paper) < 4)
                {
                    matrix.Set(cell.Row, cell.Column, Location.Empty);
                    removed = true;
                    total++;
                }
            }

            if (!removed)
            {
                break;
            }
        }

        return total.ToString();
    }

    private static IReadOnlyMatrix<Location> ParseLocations(IReadOnlyMatrix<char> input)
    {
        return input.Select(c => c == '@' ? Location.Paper : Location.Empty);
    }

    private enum Location
    {
        Paper,
        Empty
    }
}
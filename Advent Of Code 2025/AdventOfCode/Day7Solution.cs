using AdventOfCode.Framework.Solutions;
using AdventOfCode.Framework.Tools;

namespace AdventOfCode;

[Solution(Day = 7)]
internal class Day7Solution : ISolution
{
    /// <inheritdoc />
    public string SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var manifold = ParseManifold(input.Matrix);

        var currentRowBeams = Enumerable.Repeat(false, manifold.Columns).ToList();
        var nextRowBeams = Enumerable.Repeat(false, manifold.Columns).ToList();

        var start = manifold.GetRow(0).Single(l => l.Value == ManifoldLocation.Start);
        currentRowBeams[start.Column] = true;

        var splits = 0;

        for (var row = 0; row < manifold.Rows; row++)
        {
            for (var column = 0; column < manifold.Columns; column++)
            {
                if (!currentRowBeams[column])
                {
                    continue;
                }

                switch (manifold[row, column].Value)
                {
                    case ManifoldLocation.Start:
                    case ManifoldLocation.Empty:
                        nextRowBeams[column] = true;
                        break;
                    case ManifoldLocation.Splitter:
                        if (column - 1 >= 0)
                        {
                            nextRowBeams[column - 1] = true;
                        }
                        if (column + 1 < manifold.Columns)
                        {
                            nextRowBeams[column + 1] = true;
                        }
                        splits++;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            (currentRowBeams, nextRowBeams) = (nextRowBeams, currentRowBeams);
            Fill(nextRowBeams, false);
        }

        return splits.ToString();
    }

    /// <inheritdoc />
    public string SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var manifold = ParseManifold(input.Matrix);

        var currentRowTimelines = Enumerable.Repeat(0L, manifold.Columns).ToList();
        var nextRowTimelines = Enumerable.Repeat(0L, manifold.Columns).ToList();

        var start = manifold.GetRow(0).Single(l => l.Value == ManifoldLocation.Start);
        currentRowTimelines[start.Column] = 1;

        for (var row = 0; row < manifold.Rows; row++)
        {
            for (var column = 0; column < manifold.Columns; column++)
            {
                var timelines = currentRowTimelines[column];

                switch (manifold[row, column].Value)
                {
                    case ManifoldLocation.Start:
                    case ManifoldLocation.Empty:
                        nextRowTimelines[column] += timelines;
                        break;
                    case ManifoldLocation.Splitter:
                        if (column - 1 >= 0)
                        {
                            nextRowTimelines[column - 1] += timelines;
                        }
                        if (column + 1 < manifold.Columns)
                        {
                            nextRowTimelines[column + 1] += timelines;
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            (currentRowTimelines, nextRowTimelines) = (nextRowTimelines, currentRowTimelines);
            Fill(nextRowTimelines, 0);
        }

        return currentRowTimelines.Sum().ToString();
    }

    private static IReadOnlyMatrix<ManifoldLocation> ParseManifold(IReadOnlyMatrix<char> input)
    {
        return input.Select(l => l switch
        {
            'S' => ManifoldLocation.Start,
            '.' => ManifoldLocation.Empty,
            '^' => ManifoldLocation.Splitter,
            _ => throw new ArgumentOutOfRangeException()
        });
    }

    private static void Fill<T>(List<T> list, T value)
    {
        for (var i = 0; i < list.Count; i++)
        {
            list[i] = value;
        }
    }

    private enum ManifoldLocation
    {
        Start,
        Empty,
        Splitter
    }
}
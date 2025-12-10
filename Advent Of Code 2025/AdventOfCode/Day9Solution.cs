using System.Diagnostics;
using System.Formats.Asn1;
using AdventOfCode.Framework.Solutions;

namespace AdventOfCode;

[Solution(Day = 9)]
internal class Day9Solution : ISolution
{
    /// <inheritdoc />
    public string SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var redTilePoints = ParseRedTilePoints(input.Lines);

        var areas = new List<long>();

        for (var i = 0; i < redTilePoints.Count; i++)
        {
            for (var j = i + 1; j < redTilePoints.Count; j++)
            {
                areas.Add(redTilePoints[i].AreaTo(redTilePoints[j]));
            }
        }

        return areas.Max().ToString();
    }

    /// <inheritdoc />
    public string SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var redTilePoints = ParseRedTilePoints(input.Lines);

        var lines = new List<Line>();

        for (var i = 0; i < redTilePoints.Count - 1; i++)
        {
            lines.Add(new Line(redTilePoints[i], redTilePoints[i + 1]));
        }

        var areas = new List<long>();

        for (var i = 0; i < redTilePoints.Count; i++)
        {
            for (var j = i + 1; j < redTilePoints.Count; j++)
            {
                if (redTilePoints[i].AreaTo(redTilePoints[j]) == 50)
                {
                    Debugger.Break();
                }

                var invalid = false;

                foreach (var line in lines)
                {
                    // var b1 = line.Start.IsBetweenExclusive(redTilePoints[i], redTilePoints[j]) && !line.End.IsBetweenInclusive(redTilePoints[i], redTilePoints[j]);
                    // var b2 = line.End.IsBetweenExclusive(redTilePoints[i], redTilePoints[j]) && !line.Start.IsBetweenInclusive(redTilePoints[i], redTilePoints[j]);
                    //
                    // if (b1 || b2)
                    // {
                    //     invalid = true;
                    // }
                }

                if (!invalid)
                {
                    areas.Add(redTilePoints[i].AreaTo(redTilePoints[j]));
                }
            }
        }

        return areas.Max().ToString();
    }

    private static IReadOnlyList<Point> ParseRedTilePoints(IEnumerable<string> input)
    {
        var points = new List<Point>();

        foreach (var line in input)
        {
            var split = line.Split(',');
            var x = long.Parse(split[0]);
            var y = long.Parse(split[1]);
            points.Add(new Point(x, y));
        }

        return points;
    }

    private readonly record struct Point(long X, long Y)
    {
        internal long AreaTo(Point other)
        {
            return (Math.Abs(X - other.X) + 1) * (Math.Abs(Y - other.Y) + 1);
        }

        internal bool IsBetweenInclusive(Point point1, Point point2)
        {
            return (long.Min(point1.X, point2.X) <= X && X <= long.Max(point1.X, point2.X)) && (long.Min(point1.Y, point2.Y) <= Y && Y <= long.Max(point1.Y, point2.Y));
        }
    }

    private readonly record struct Rectangle(Point Point1, Point Point2)
    {
        internal long Area => Point1.AreaTo(Point2);
    }

    private readonly record struct Line(Point Start, Point End)
    {
        internal bool Cuts(Rectangle rectangle)
        {
            throw new NotImplementedException();
        }

        private bool BetweenExclusive(long value, long bound1, long bound2)
        {
            return long.Min(bound1, bound2) < value && value < long.Max(bound1, bound2);
        }

        private bool BetweenInclusive(long value, long bound1, long bound2)
        {
            return long.Min(bound1, bound2) <= value && value <= long.Max(bound1, bound2);
        }
    }
}
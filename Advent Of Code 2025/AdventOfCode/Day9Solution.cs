using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Formats.Asn1;
using System.Runtime.Serialization;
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
                var rectangle = new Rectangle(redTilePoints[i], redTilePoints[j]);
                areas.Add(rectangle.Area);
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
                var rectangle = new Rectangle(redTilePoints[i], redTilePoints[j]);

                if (!lines.Any(l => l.Intersects(rectangle)))
                {
                    areas.Add(rectangle.Area);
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

    private readonly record struct Point(long X, long Y);

    private readonly record struct Rectangle(Point Point1, Point Point2)
    {
        internal long Area => (Math.Abs(Point1.X - Point2.X) + 1) * (Math.Abs(Point1.Y - Point2.Y) + 1);
    }

    private readonly record struct Line(Point Start, Point End)
    {
        internal bool Intersects(Rectangle rectangle)
        {
            if (Start.X == End.X)
            {
                return Between(Start.X, rectangle.Point1.X, rectangle.Point2.X) && Intersets(Start.Y, End.Y, rectangle.Point1.Y, rectangle.Point2.Y);
            }
            else if (Start.Y == End.Y)
            {
                return Between(Start.Y, rectangle.Point1.Y, rectangle.Point2.Y) && Intersets(Start.X, End.X, rectangle.Point1.X, rectangle.Point2.X);
            }
            else
            {
                throw new NotSupportedException();
            }
        }

        private static bool Between(long value, long start, long end)
        {
            return long.Min(start, end) < value && value < long.Max(start, end);
        }

        private static bool Intersets(
            long line1Start,
            long line1End,
            long line2Start,
            long line2End)
        {
            return long.Min(line1Start, line1End) < long.Max(line2Start, line2End) && long.Min(line2Start, line2End) < long.Max(line1Start, line1End);
        }
    }
}
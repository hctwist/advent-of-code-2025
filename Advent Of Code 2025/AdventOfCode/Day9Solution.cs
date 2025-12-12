using System.ComponentModel.DataAnnotations;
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
            logger.Log($"Point {i}");

            for (var j = i + 1; j < redTilePoints.Count; j++)
            {
                if (redTilePoints[i] == new Point(11, 1) && redTilePoints[j] == new Point(2, 5))
                {
                    Debugger.Break();
                }

                var rectangle = new Rectangle(redTilePoints[i], redTilePoints[j]);

                var invalid = false;

                foreach (var line in lines)
                {
                    if (line.Intersects(rectangle))
                    {
                        invalid = true;
                        break;
                    }
                }

                if (!invalid)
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

        internal IEnumerable<Line> Edges
        {
            get
            {
                // Left
                yield return new Line(Point1, new Point(Point1.X, Point2.Y));

                // Top
                yield return new Line(Point1, new Point(Point2.X, Point1.Y));

                // Right
                yield return new Line(Point2, new Point(Point2.X, Point1.Y));

                // Bottom
                yield return new Line(Point2, new Point(Point1.X, Point2.Y));
            }
        }
    }

    private readonly record struct Line(Point Start, Point End)
    {
        private double M => ((double)End.Y - Start.Y) / (End.X - Start.X);

        private double C => Start.Y - M * Start.X;

        internal bool Intersects(Rectangle rectangle)
        {
            var @this = this;
            return rectangle.Edges.Any(e => @this.Intersects(e));
        }

        private bool Intersects(Line other)
        {
            if (M == other.M)
            {
                return false;
            }

            double x;

            if (M == double.PositiveInfinity)
            {
                x = Start.X;
            }
            else if (other.M == double.PositiveInfinity)
            {
                x = other.Start.X;
            }
            else
            {
                x = (other.C - C) / (M - other.M);
            }

            var y = M * x + C;

            return Between(x, Start.X, End.X) && Between(y, Start.Y, End.Y) && Between(x, other.Start.X, other.End.X) && Between(y, other.Start.Y, other.End.Y);
        }

        private static bool Between(double x, long start, long end)
        {
            return double.Min(start, end) < x && x < double.Max(start, end);
        }
    }
}
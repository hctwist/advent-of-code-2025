using AdventOfCode.Framework.Solutions;

namespace AdventOfCode;

[Solution(Day = 5)]
internal class Day5Solution : ISolution
{
    /// <inheritdoc />
    public string SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var database = ParseDatabase(input.Lines);

        return database.AvailableIds.Count(id => database.FreshIdRanges.Any(r => r.Contains(id))).ToString();
    }

    /// <inheritdoc />
    public string SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var database = ParseDatabase(input.Lines);

        var sortedRanges = database.FreshIdRanges.OrderBy(r => r.Start).ToList();

        var freshIds = sortedRanges[0].Size;

        var cursor = sortedRanges[0].End + 1;

        for (var i = 1; i < sortedRanges.Count; i++)
        {
            var range = sortedRanges[i];

            cursor = long.Max(cursor, range.Start);
            freshIds += long.Max(0, range.End - cursor + 1);
            cursor = long.Max(cursor, range.End + 1);
        }

        return freshIds.ToString();
    }

    private static Database ParseDatabase(IReadOnlyList<string> input)
    {
        var freshIdRanges = new List<IdRange>();
        var availableIds = new List<long>();

        var i = 0;

        for (; i < input.Count; i++)
        {
            if (string.IsNullOrEmpty(input[i]))
            {
                break;
            }

            var split = input[i].Split("-");
            var range = new IdRange(long.Parse(split[0]), long.Parse(split[1]));
            freshIdRanges.Add(range);
        }

        i++;

        for (; i < input.Count; i++)
        {
            availableIds.Add(long.Parse(input[i]));
        }

        return new Database(freshIdRanges, availableIds);
    }

    private readonly record struct IdRange(long Start, long End)
    {
        internal long Size => End - Start + 1;

        internal bool Contains(long id)
        {
            return Start <= id && id <= End;
        }
    }

    private readonly record struct Database(IEnumerable<IdRange> FreshIdRanges, IEnumerable<long> AvailableIds);
}
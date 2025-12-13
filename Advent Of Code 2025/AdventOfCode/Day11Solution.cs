using AdventOfCode.Framework.Solutions;

namespace AdventOfCode;

[Solution(Day = 11)]
internal class Day11Solution : ISolution
{
    /// <inheritdoc />
    public string SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var devices = ParseDevices(input.Lines);

        var pathCount = 0;

        var pathDevices = new Stack<string>();
        pathDevices.Push("you");

        while (pathDevices.TryPop(out var deviceName))
        {
            if (deviceName == "out")
            {
                pathCount++;
                continue;
            }

            var device = devices.Single(d => d.Name == deviceName);

            foreach (var output in device.Outputs)
            {
                pathDevices.Push(output);
            }
        }

        return pathCount.ToString();
    }

    /// <inheritdoc />
    public string SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var devices = ParseDevices(input.Lines);

        var pathFinder = new FftDacPassingPathFinder(devices);

        return pathFinder.CountPaths().ToString();
    }

    private static IEnumerable<Device> ParseDevices(IEnumerable<string> input)
    {
        foreach (var line in input)
        {
            var split = line.Split(": ");
            var outputs = split[1].Split(" ");

            yield return new Device(split[0], outputs);
        }
    }

    private readonly record struct Device(string Name, IReadOnlyList<string> Outputs);

    private class FftDacPassingPathFinder
    {
        private readonly IEnumerable<Device> devices;

        private readonly Dictionary<string, PathCounts> cache;

        internal FftDacPassingPathFinder(IEnumerable<Device> devices)
        {
            this.devices = devices;

            cache = [];
        }

        internal long CountPaths()
        {
            return CountPaths("svr").WithBothCount;
        }

        private PathCounts CountPaths(string from)
        {
            if (from == "out")
            {
                return new PathCounts(1, 0, 0, 0);
            }

            if (cache.TryGetValue(from, out var cachedPathCounts))
            {
                return cachedPathCounts;
            }

            var device = devices.Single(d => d.Name == from);

            var outputPathCounts = new PathCounts(0, 0, 0, 0);

            foreach (var output in device.Outputs)
            {
                outputPathCounts += CountPaths(output);
            }

            var pathCounts = from switch
            {
                "fft" => new PathCounts(0, outputPathCounts.WithFftCount + outputPathCounts.WithNeitherCount, 0, outputPathCounts.WithBothCount + outputPathCounts.WithDacCount),
                "dac" => new PathCounts(0, 0, outputPathCounts.WithDacCount + outputPathCounts.WithNeitherCount, outputPathCounts.WithBothCount + outputPathCounts.WithFftCount),
                _ => outputPathCounts
            };

            cache[from] = pathCounts;

            return pathCounts;
        }

        private readonly record struct PathCounts(
            long WithNeitherCount,
            long WithFftCount,
            long WithDacCount,
            long WithBothCount)
        {
            public static PathCounts operator +(PathCounts left, PathCounts right)
            {
                return new PathCounts(
                    left.WithNeitherCount + right.WithNeitherCount,
                    left.WithFftCount + right.WithFftCount,
                    left.WithDacCount + right.WithDacCount,
                    left.WithBothCount + right.WithBothCount);
            }
        }
    }
}
using System.Collections;
using System.Text.RegularExpressions;
using AdventOfCode.Framework.Solutions;

namespace AdventOfCode;

[Solution(Day = 10)]
internal class Day10Solution : ISolution
{
    /// <inheritdoc />
    public string? SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var machines = ParseMachines(input.Lines);

        return machines.Sum(GetMinimumToggleCountForTargetLights).ToString();
    }

    private static int GetMinimumToggleCountForTargetLights(Machine machine)
    {
        var encounteredLights = new HashSet<IndicatorLights>();

        var states = new Queue<Toggled<IndicatorLights>>();
        states.Enqueue(new Toggled<IndicatorLights>(0, new IndicatorLights(machine.TargetIndicatorLights.Count)));

        while (states.TryDequeue(out var state))
        {
            foreach (var buttonsSchematic in machine.ButtonsSchematics)
            {
                var newLights = state.Value.Toggle(buttonsSchematic);

                if (newLights.Equals(new IndicatorLights(machine.TargetIndicatorLights)))
                {
                    return state.ToggleCount + 1;
                }

                if (encounteredLights.Add(newLights))
                {
                    states.Enqueue(new Toggled<IndicatorLights>(state.ToggleCount + 1, newLights));
                }
            }
        }

        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public string? SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var machines = ParseMachines(input.Lines);

        return machines.Sum(GetMinimumToggleCountForTargetJoltage).ToString();
    }

    private static int GetMinimumToggleCountForTargetJoltage(Machine machine)
    {
        var states = new Queue<Toggled<JoltageLevels>>();
        states.Enqueue(new Toggled<JoltageLevels>(0, new JoltageLevels(machine.JoltageRequirements.Count)));

        while (states.TryDequeue(out var state))
        {
            foreach (var buttonsSchematic in machine.ButtonsSchematics)
            {
                var newLevels = state.Value.Toggle(buttonsSchematic);

                if (newLevels.Equals(new JoltageLevels(machine.JoltageRequirements)))
                {
                    return state.ToggleCount + 1;
                }

                if (!newLevels.HasExceeded(machine.JoltageRequirements))
                {
                    states.Enqueue(new Toggled<JoltageLevels>(state.ToggleCount + 1, newLevels));
                }
            }
        }

        throw new NotImplementedException();
    }

    private static IEnumerable<Machine> ParseMachines(IEnumerable<string> input)
    {
        foreach (var line in input)
        {
            var pattern = new Regex(@"^\[(.+)\] (\(.+\)) \{(.+)\}$");

            var match = pattern.Match(line);

            var indicatorLightDiagram = match.Groups[1]
                .Value.Select(c => c switch
                {
                    '.' => false,
                    '#' => true,
                    _ => throw new ArgumentOutOfRangeException()
                })
                .ToList();

            var buttonSchematics = match.Groups[2].Value.Split(" ").Select(b => b[1..^1].Split(",").Select(int.Parse).ToList()).ToList();

            var joltageRequirements = match.Groups[3].Value.Split(",").Select(int.Parse).ToList();

            yield return new Machine(indicatorLightDiagram, buttonSchematics, joltageRequirements);
        }
    }

    private readonly record struct Machine(IReadOnlyList<bool> TargetIndicatorLights, IReadOnlyList<IReadOnlyList<int>> ButtonsSchematics, IReadOnlyList<int> JoltageRequirements);

    private readonly record struct Toggled<T>(int ToggleCount, T Value);

    private readonly struct IndicatorLights : IEquatable<IndicatorLights>
    {
        private readonly IReadOnlyList<bool> lights;

        internal IndicatorLights(int size)
        {
            lights = new bool[size];
        }

        internal IndicatorLights(IReadOnlyList<bool> lights)
        {
            this.lights = lights;
        }

        internal IndicatorLights Toggle(IReadOnlyList<int> indices)
        {
            var newLights = lights.ToList();

            foreach (var index in indices)
            {
                newLights[index] = !newLights[index];
            }

            return new IndicatorLights(newLights);
        }

        /// <inheritdoc />
        public bool Equals(IndicatorLights other)
        {
            return lights.SequenceEqual(other.lights);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return obj is IndicatorLights other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return lights.Skip(1).Aggregate(lights[0].GetHashCode(), HashCode.Combine);
        }
    }

    private readonly struct JoltageLevels : IEquatable<JoltageLevels>
    {
        private readonly IReadOnlyList<int> levels;

        internal JoltageLevels(int size)
        {
            levels = new int[size];
        }

        internal JoltageLevels(IReadOnlyList<int> levels)
        {
            this.levels = levels;
        }

        internal JoltageLevels Toggle(IReadOnlyList<int> indices)
        {
            var newLevels = levels.ToList();

            foreach (var index in indices)
            {
                newLevels[index]++;
            }

            return new JoltageLevels(newLevels);
        }

        internal bool HasExceeded(IReadOnlyList<int> levels)
        {
            if (this.levels.Count != levels.Count)
            {
                throw new ArgumentException();
            }

            for (int i = 0; i < this.levels.Count; i++)
            {
                if (this.levels[i] > levels[i])
                {
                    return true;
                }
            }

            return false;
        }

        /// <inheritdoc />
        public bool Equals(JoltageLevels other)
        {
            return levels.SequenceEqual(other.levels);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return obj is JoltageLevels other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return levels.Skip(1).Aggregate(levels[0].GetHashCode(), HashCode.Combine);
        }
    }
}
using AdventOfCode.Framework.Solutions;

namespace AdventOfCode;

[Solution(Day = 8)]
internal class Day8Solution : ISolution
{
    /// <inheritdoc />
    public string SolveProblem1(ProblemInput input, ISolutionLogger logger)
    {
        var junctionBoxes = ParseJunctionBoxes(input.Lines.SkipLast(1));
        var connectionCount = int.Parse(input.Lines[^1]);
        var connections = GenerateConnections(junctionBoxes).OrderBy(c => c.SquaredDistance).Take(connectionCount);

        var circuitAssembler = new CircuitAssembler(junctionBoxes);

        foreach (var connection in connections)
        {
            circuitAssembler.Connect(connection.Box1, connection.Box2);
        }

        return circuitAssembler.Circuits.Select(c => c.Count).OrderByDescending(c => c).Take(3).Aggregate(1, (s1, s2) => s1 * s2).ToString();
    }

    /// <inheritdoc />
    public string SolveProblem2(ProblemInput input, ISolutionLogger logger)
    {
        var junctionBoxes = ParseJunctionBoxes(input.Lines.SkipLast(1));
        var connections = GenerateConnections(junctionBoxes).OrderBy(c => c.SquaredDistance);

        var circuitAssembler = new CircuitAssembler(junctionBoxes);

        foreach (var connection in connections)
        {
            circuitAssembler.Connect(connection.Box1, connection.Box2);

            if (circuitAssembler.Circuits.Count == 1)
            {
                return (connection.Box1.X * connection.Box2.X).ToString();
            }
        }

        throw new InvalidOperationException($"Completed all connections with {circuitAssembler.Circuits.Count} circuits");
    }

    private static IReadOnlyList<JunctionBox> ParseJunctionBoxes(IEnumerable<string> input)
    {
        var junctionBoxes = new List<JunctionBox>();

        foreach (var line in input)
        {
            var split = line.Split(',');
            var x = int.Parse(split[0]);
            var y = int.Parse(split[1]);
            var z = int.Parse(split[2]);

            junctionBoxes.Add(new JunctionBox(x, y, z));
        }

        return junctionBoxes;
    }

    private static IEnumerable<Connection> GenerateConnections(IReadOnlyList<JunctionBox> junctionBoxes)
    {
        for (var i = 0; i < junctionBoxes.Count; i++)
        {
            for (var j = i + 1; j < junctionBoxes.Count; j++)
            {
                yield return new Connection(junctionBoxes[i], junctionBoxes[j]);
            }
        }
    }

    private readonly record struct JunctionBox(long X, long Y, long Z)
    {
        internal long SquaredDistanceTo(JunctionBox other)
        {
            return (X - other.X) * (X - other.X) + (Y - other.Y) * (Y - other.Y) + (Z - other.Z) * (Z - other.Z);
        }
    }

    private readonly record struct Connection(JunctionBox Box1, JunctionBox Box2)
    {
        internal long SquaredDistance => Box1.SquaredDistanceTo(Box2);
    }

    private class CircuitAssembler
    {
        private readonly List<HashSet<JunctionBox>> circuits;

        internal CircuitAssembler(IEnumerable<JunctionBox> junctionBoxes)
        {
            circuits = junctionBoxes.Select(p => new HashSet<JunctionBox>() { p }).ToList();
        }

        internal IReadOnlyList<IReadOnlySet<JunctionBox>> Circuits => circuits;

        internal void Connect(JunctionBox box1, JunctionBox box2)
        {
            var circuit1Index = circuits.FindIndex(c => c.Contains(box1));
            var circuit2Index = circuits.FindIndex(c => c.Contains(box2));

            if (circuit1Index == circuit2Index)
            {
                return;
            }

            // Move all boxes from circuit 2 to circuit 1
            foreach (var box in circuits[circuit2Index])
            {
                circuits[circuit1Index].Add(box);
            }

            // Remove circuit 2
            circuits.RemoveAt(circuit2Index);
        }
    }
}
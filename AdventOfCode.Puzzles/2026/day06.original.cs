using System.Diagnostics;

namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 06, CodeType.Original)]
public partial class Day_06_Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var connections = BuildConnections(input);
		var sideLength = (int)Math.Sqrt(connections.Count);
		var map = BuildMap(connections, sideLength);

		var part1 = map[(sideLength / 2, sideLength / 2)].ToString();
		var part2 = DoPart2(map);

		return (part1, part2);
	}

	private static Dictionary<int, HashSet<int>> BuildConnections(PuzzleInput input)
	{
		var connections = new Dictionary<int, HashSet<int>>();

		foreach (var l in input.Lines)
		{
			var match = ConnectionsRegex.Match(l);
			var from = int.Parse(match.Groups["from"].Value);

			foreach (var c in match.Groups["to"].Captures.OfType<Capture>())
			{
				var to = int.Parse(c.Value);
				connections.GetOrAdd(from, _ => []).Add(to);
				connections.GetOrAdd(to, _ => []).Add(from);
			}
		}

		return connections;
	}

	private static string DoPart2(Dictionary<(int, int), int> map)
	{
		var transform = CreateTransform(
			map.First(kvp => kvp.Value == 1).Key,
			map.First(kvp => kvp.Value == 2).Key,
			map.First(kvp => kvp.Value == 3).Key,
			(47, 30),
			(29, 59),
			(56, 35)
		);

		var (x, y) = transform(map.First(kvp => kvp.Value == 2026).Key);
		return $"{x},{y}";
	}

	static Func<(int X, int Y), (int X, int Y)> CreateTransform(
		(int X, int Y) p0,
		(int X, int Y) p1,
		(int X, int Y) p2,
		(int X, int Y) q0,
		(int X, int Y) q1,
		(int X, int Y) q2
	)
	{
		var px1 = p1.X - p0.X;
		var py1 = p1.Y - p0.Y;
		var px2 = p2.X - p0.X;
		var py2 = p2.Y - p0.Y;

		var qx1 = q1.X - q0.X;
		var qy1 = q1.Y - q0.Y;
		var qx2 = q2.X - q0.X;
		var qy2 = q2.Y - q0.Y;

		var det = (px1 * py2) - (px2 * py1);

		var a = ((qx1 * py2) - (qx2 * py1)) / det;
		var b = ((qx2 * px1) - (qx1 * px2)) / det;
		var c = ((qy1 * py2) - (qy2 * py1)) / det;
		var d = ((qy2 * px1) - (qy1 * px2)) / det;

		var tx = q0.X - (a * p0.X) - (b * p0.Y);
		var ty = q0.Y - (c * p0.X) - (d * p0.Y);

		return ((int X, int Y) p) => (
			(a * p.X) + (b * p.Y) + tx,
			(c * p.X) + (d * p.Y) + ty
		);
	}

	private static Dictionary<(int, int), int> BuildMap(
		Dictionary<int, HashSet<int>> connections,
		int sideLength
	)
	{
		var corners = connections
			.Where(kvp => kvp.Value.Count == 2)
			.Select(kvp => kvp.Key)
			.ToList();

		var map = new Dictionary<(int, int), int>()
		{
			[(0, 0)] = corners[0],
		};

		BuildTop(connections, map, sideLength);

		for (var row = 1; row < sideLength; row++)
			BuildRow(connections, map, row, sideLength);

		return map;
	}

	private static void BuildTop(Dictionary<int, HashSet<int>> connections, Dictionary<(int, int), int> map, int sideLength)
	{
		var currentId = map[(0, 0)];

		for (var i = 1; i < sideLength; i++)
		{
			var nextId = connections[currentId]
				.First(
					n =>
						!map.ContainsValue(n)
						&& connections[n].Count is 2 or 3
				);

			map[(i, 0)] = nextId;
			currentId = nextId;
		}
	}

	private static void BuildRow(Dictionary<int, HashSet<int>> connections, Dictionary<(int, int), int> map, int row, int sideLength)
	{
		var aboveId = map[(0, row - 1)];
		var currentId = connections[aboveId].Single(n => !map.ContainsValue(n));

		map[(0, row)] = currentId;

		for (var i = 1; i < sideLength; i++)
		{
			aboveId = map[(i, row - 1)];
			var nextId = connections[aboveId]
				.Intersect(connections[currentId])
				.Single(n => !map.ContainsValue(n));

			map[(i, row)] = nextId;
			currentId = nextId;
		}
	}

	[GeneratedRegex(@"^(?<from>\d+)-((?<to>\d+)(,|$))+")]
	private static partial Regex ConnectionsRegex { get; }
}

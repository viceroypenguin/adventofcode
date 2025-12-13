namespace AdventOfCode.Puzzles._2025;

[Puzzle(2025, 04, CodeType.Fastest)]
public partial class Day_04_Fastest : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		Span<byte> map = input.Bytes.ToArray();
		var stride = map.IndexOf((byte)'\n') + 1;

		Span<(int dx, int dy)> adjacent =
		[
			(-1, -stride),
			(0, -stride),
			(1, -stride),
			(-1, 0),
			(1, 0),
			(-1, stride),
			(0, stride),
			(1, stride),
		];

		var queue1 = new HashSet<(int x, int y)>(2048);
		var queue2 = new HashSet<(int x, int y)>(2048);

		for (var y = 0; y < map.Length; y += stride)
		{
			var line = map[y..(y + stride - 1)];

			for (var x = 0; x < line.Length; x++)
			{
				if (
					line[x] == '@'
					&& CanAccessPaper(map, adjacent, stride, x, y)
				)
				{
					queue1.Add((x, y));
				}
			}
		}

		var part1 = queue1.Count; var part2 = 0;

		while (queue1.Count > 0)
		{
			part2 += queue1.Count;

			(queue1, queue2) = (queue2, queue1);
			foreach (var (x, y) in queue2)
				map[y + x] = (byte)'.';

			foreach (var (x, y) in queue2)
			{
				foreach (var (ax, ay) in adjacent)
				{
					if (
						!(y + ay).Between(0, map.Length - 1)
						|| !(x + ax).Between(0, stride - 1)
					)
					{
						continue;
					}

					if (
						map[y + ay + x + ax] == '@'
						&& !queue1.Contains((x + ax, y + ay))
						&& CanAccessPaper(map, adjacent, stride, x + ax, y + ay)
					)
					{
						queue1.Add((x + ax, y + ay));
					}
				}
			}

			queue2.Clear();
		}

		return (part1.ToString(), part2.ToString());

		static bool CanAccessPaper(
			Span<byte> map,
			Span<(int dx, int dy)> adjacent,
			int stride,
			int x, int y
		)
		{
			var count = 0;
			foreach (var (ax, ay) in adjacent)
			{
				if (
					!(y + ay).Between(0, map.Length - 1)
					|| !(x + ax).Between(0, stride - 1)
				)
				{
					continue;
				}

				if (map[y + ay + x + ax] == '@')
				{
					count++;
					if (count >= 4)
						return false;
				}
			}

			return true;
		}
	}
}

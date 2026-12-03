namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 03, CodeType.Fastest)]
public class Day_03_Fastest : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var points = input.Bytes
			.GetMap()
			.GetMapPoints()
			.Where(p => p.item == '#')
			.Select(p => p.p)
			.ToHashSet();

		var part1 = 0;
		var part2 = 0;

		foreach (var (px, py) in points)
		{
			foreach (var (qx, qy) in points)
			{
				if (px == qx && py == qy)
					continue;

				if (px <= qx || py < qy)
					continue;

				var xOffset = qx - px;
				var yOffset = qy - py;

				if (!points.Contains((px - yOffset, py + xOffset))
					|| !points.Contains((qx - yOffset, qy + xOffset)))
				{
					continue;
				}

				part2++;
				if (yOffset == 0)
					part1++;
			}
		}

		return (part1.ToString(), part2.ToString());
	}
}

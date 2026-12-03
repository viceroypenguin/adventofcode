namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 03, CodeType.Original)]
public class Day_03_Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var map = input.Bytes.GetMap();

		var part1 = 0;
		for (var y = 0; y < map.Length; y++)
		{
			for (var x = 0; x < map[y].Length; x++)
			{
				if (map[y][x] != '#')
					continue;

				for (var a = 1; y + a < map.Length && x + a < map[y].Length; a++)
				{
					if (map[y + a][x] != '#')
						continue;

					if (map[y][x + a] != '#')
						continue;

					if (map[y + a][x + a] != '#')
						continue;

					part1++;
				}
			}
		}

		var part2 = 0;
		for (var y = 0; y < map.Length; y++)
		{
			for (var x = 0; x < map[y].Length; x++)
			{
				if (map[y][x] != '#')
					continue;

				for (var a = 1; a < map.Length; a++)
				{
					for (var offset = 0; offset < a; offset++)
					{
						if (!(y + offset, x + a - offset).IsValid(map) || map[y + offset][x + a - offset] != '#')
							continue;

						if (!(y + a - offset, x - offset).IsValid(map) || map[y + a - offset][x - offset] != '#')
							continue;

						if (!(y + a, x + a - offset - offset).IsValid(map) || map[y + a][x + a - offset - offset] != '#')
							continue;

						part2++;
					}
				}
			}
		}

		return (part1.ToString(), part2.ToString());
	}
}

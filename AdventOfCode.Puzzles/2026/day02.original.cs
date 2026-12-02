namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 02, CodeType.Original)]
public class Day_02_Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var pattern = "roygbv";

		var part1 = 0;
		foreach (var c in input.Bytes)
		{
			if (c == '\n')
				break;

			part1++;

			while (pattern[part1 % pattern.Length] != c)
				part1++;
		}

		var part2 = 0;

		foreach (var c in input.Bytes.OrderBy(c => (int)c switch { 'r' => 0, 'v' => 1, 'b' => 2, 'g' => 3, 'y' => 4, 'o' => 5, _ => 6 }))
		{
			if (c == '\n')
				break;

			part2++;

			while (pattern[part2 % pattern.Length] != c)
				part2++;
		}

		return (part1.ToString(), part2.ToString());
	}
}

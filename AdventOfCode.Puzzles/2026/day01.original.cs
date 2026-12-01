namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 01, CodeType.Original)]
public class Day_01_Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var groups = input.Lines
			.Select(int.Parse)
			.CountBy(x => x)
			.ToList();

		var part1 = groups
			.OrderByDescending(x => x.Value)
			.Take(3)
			.Aggregate(1L, (a, b) => a * b.Key)
			.ToString();

		var part2 = groups
			.OrderBy(x => x.Value)
			.Take(3)
			.Aggregate(1L, (a, b) => a * b.Key)
			.ToString();

		return (part1, part2);
	}
}

namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 05, CodeType.Original)]
public class Day_05_Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var instructions = input.Text[..^1]
			.Split([' '], StringSplitOptions.RemoveEmptyEntries)
			.Select<string, Func<string, string>>(s =>
				s.AsSpan() switch
				{
					"[oct]" =>
						s => Convert.ToString(int.Parse(s), 8),

					"[bksp]" =>
						s => s.Length <= 1 ? "0" : s[..^1],

					['[', '*', .. var str, ']'] when int.TryParse(str, out var num) =>
						s => (int.Parse(s) * num).ToString(),

					['[', '/', .. var str, ']'] when int.TryParse(str, out var num) =>
						s => (int.Parse(s) / num).ToString(),

					['[', var f, '-', '>', var t, ']'] =>
						s => s.Replace(f, t),

					['[', var c, ']'] =>
						s => s == "0" ? $"{c}" : s + c,

					_ => throw new InvalidOperationException(),
				}
			)
			.ToArray();

		return (
			Process1(instructions),
			Process2(instructions)
		);
	}

	private static string Process1(
		Func<string, string>[] instructions
	)
	{
		var part1 = new HashSet<string>(["0"]);
		Process1(part1, instructions, "0");
		return part1.Sum(long.Parse).ToString();
	}

	private static void Process1(
		HashSet<string> part1,
		Func<string, string>[] instructions,
		string current,
		int level = 1
	)
	{
		foreach (var i in instructions)
		{
			var tmp = i(current);
			part1.Add(tmp);

			if (level < 3)
				Process1(part1, instructions, tmp, level + 1);
		}
	}

	private static string Process2(
		Func<string, string>[] instructions
	)
	{
		var part2 = new HashSet<string>();
		var seen = new HashSet<(string, int)>();
		var queue = new Queue<string>(["0"]);

		while (queue.TryDequeue(out var current))
		{
			foreach (var (index, transform) in instructions.Index())
			{
				if (!seen.Add((current, index)))
					continue;

				var tmp = transform(current);

				if (tmp.Length > 4)
					continue;

				part2.Add(tmp);
				queue.Enqueue(tmp);
			}
		}

		return part2.Sum(long.Parse).ToString();
	}
}

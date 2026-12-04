namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 04, CodeType.Original)]
public class Day_04_Original : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var part1 = input.Lines.Sum(GetMinInstructions);
		var part2 = GetMinInstructions(input.Text.Replace("\n", ""));

		return (part1.ToString(), part2.ToString());
	}

	private int GetMinInstructions(string barcode)
	{
next:
		for (var i = 1; i <= barcode.Length; i++)
		{
			for (var j = 0; j < i; j++)
			{
				var possible = default(char?);

				for (var k = j; k < barcode.Length; k += i)
				{
					if (barcode[k] == '?')
						continue;

					if (possible == null)
						possible = barcode[k];
					else if (possible != barcode[k])
						continue next;
				}
			}

			return i;
		}

		return barcode.Length;
	}
}

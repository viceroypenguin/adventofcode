using System.Buffers;

namespace AdventOfCode.Puzzles._2023;

[Puzzle(2023, 03, CodeType.Fastest)]
public sealed partial class Day_03_Fastest : IPuzzle
{
	private static readonly SearchValues<byte> s_symbols = SearchValues.Create("0123456789."u8);

	public (string, string) Solve(PuzzleInput input)
	{
		var span = input.Span;
		var stride = span.IndexOf((byte)'\n') + 1;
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

		var part1 = 0;
		var part2 = 0;

		for (var y = stride; y < span.Length; y += stride)
		{
			var line = span[y..(y + stride - 1)];

			for (var x = 0; x < line.Length; x++)
			{
				var advance = line[x..].IndexOfAnyExcept(s_symbols);
				if (advance == -1)
					break;

				x += advance;

				var number1 = 0;
				foreach (var (dx, dy) in adjacent)
				{
					if (
						(x + dx).Between(0, stride - 1)
						|| (y + dy).Between(0, span.Length - 1)
					)
					{
						continue;
					}

					if (!span[y + dy + x + dx].Between((byte)'0', (byte)'9'))
					{
						continue;
					}

					var number = SweepAndReplace(span[(y + dy)..(y + dy + stride - 1)], x + dx);

					if (span[y + x] != '*')
					{
						part1 += number;
						break;
					}

					if (number1 == 0)
					{
						part1 += number;
						number1 = number;
					}
					else if (number1 != number)
					{
						part1 += number;
						part2 += number1 * number;
						break;
					}
				}
			}
		}

		return (part1.ToString(), part2.ToString());
	}

	private static int SweepAndReplace(ReadOnlySpan<byte> line, int x)
	{
		var xStart = x;
		while (xStart > 0 && line[xStart - 1].Between((byte)'0', (byte)'9'))
		{
			xStart--;
		}

		var xEnd = x;
		while (xEnd < line.Length && line[xEnd].Between((byte)'0', (byte)'9'))
		{
			xEnd++;
		}

		var (output, _) = line[xStart..xEnd].AtoI();
		return output;
	}
}

using System.Collections.Frozen;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 03, CodeType.Fastest)]
public class Day_03_Fastest : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var points = BuildMapPoints(input.Span);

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

	private static FrozenSet<(int, int)> BuildMapPoints(
		ReadOnlySpan<byte> span
	)
	{
		var list = new List<(int, int)>();
		var target = Vector256.Create((byte)'#');

		var y = 0;
		foreach (var line in span.EnumerateLines())
		{
			ref var address = ref MemoryMarshal.GetReference(line);
			var x = 0;

			for (; x <= line.Length - Vector256<byte>.Count;
				   x += Vector256<byte>.Count)
			{
				var bytes = Vector256.LoadUnsafe(ref address, (nuint)x);

				var mask = Vector256.ExtractMostSignificantBits(
					Vector256.Equals(bytes, target)
				);

				while (mask != 0)
				{
					list.Add((x + BitOperations.TrailingZeroCount(mask), y));
					mask &= mask - 1;
				}
			}

			for (; x < line.Length; x++)
			{
				if (line[x] == '#')
					list.Add((x, y));
			}

			y++;
		}

		return FrozenSet.Create(
			CollectionsMarshal.AsSpan(list)
		);
	}
}

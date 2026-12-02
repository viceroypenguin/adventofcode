using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace AdventOfCode.Puzzles._2026;

[Puzzle(2026, 02, CodeType.Fastest)]
public class Day_02_Fastest : IPuzzle
{
	public (string, string) Solve(PuzzleInput input)
	{
		var span = input.Span[..^1];

		ref var address = ref MemoryMarshal.GetReference(span);

		var i = 0;
		var sum = Vector256<ulong>.Zero;
		var six = Vector256.Create((byte)6);

		// -1 to account for load with offset
		for (; i <= span.Length - 1 - Vector256<byte>.Count; i += Vector256<byte>.Count)
		{
			var start = GetIndexValues(Vector256.LoadUnsafe(ref address, (nuint)i));
			var next = GetIndexValues(Vector256.LoadUnsafe(ref address, (nuint)(i + 1)));

			var distance = next - start;

			distance += Vector256.AndNot(
				six,
				Vector256.GreaterThan(
					distance.AsSByte(),
					Vector256<sbyte>.Zero
				).AsByte()
			);

			sum += Avx2.SumAbsoluteDifferences(
				distance,
				Vector256<byte>.Zero
			).AsUInt64();
		}

		var part1 = (long)Vector256.Sum(sum);

		// skipped the first value, add it now
		part1 += Lookup[((span[0] + 1) >> 1) & 0x0F] switch { 0 => 6, var v => v };

		for (; i < span.Length - 1; i++)
		{
			var start = Lookup[((span[i] + 1) >> 1) & 0x0F];
			var next = Lookup[((span[i + 1] + 1) >> 1) & 0x0F];

			var distance = next - start;

			part1 += distance <= 0 ? distance + 6 : distance;
		}

		var part2 = (span.Length * 6) -
			true switch
			{
				_ when span.Contains((byte)'o') => 5,
				_ when span.Contains((byte)'y') => 4,
				_ when span.Contains((byte)'g') => 3,
				_ when span.Contains((byte)'b') => 2,
				_ when span.Contains((byte)'v') => 1,
				_ => 0,
			};

		return (part1.ToString(), part2.ToString());
	}

	private static ReadOnlySpan<byte> Lookup =>
		[
			0, 4, 0, 0, 3, 0, 0, 0,
			1, 0, 0, 5, 0, 2, 0, 0,
			0, 4, 0, 0, 3, 0, 0, 0,
			1, 0, 0, 5, 0, 2, 0, 0,
		];

	private static Vector256<byte> GetIndexValues(Vector256<byte> bytes)
	{
		return Avx2.Shuffle(
			Vector256.Create(Lookup),
			Avx2.Average(bytes, Vector256<byte>.Zero)
		);
	}
}

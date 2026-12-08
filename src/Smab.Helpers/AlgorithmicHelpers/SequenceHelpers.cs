namespace Smab.Helpers;

public static class SequenceHelpers {

	/// <summary>
	///		Generates a sequence of Triangular Numbers
	///		1, 3, 6, 10, 15 ...
	/// </summary>
	/// <param name="count">The number of sequential integers to generate</param>
	/// <param name="startAtZero">Start the sequence with the value 0</param>
	/// <returns>An IEnumerable<Int32> in C# or IEnumerable(Of Int32) in Visual Basic that contains a range of sequential triangular numbers.</returns>
	public static IEnumerable<T> TriangularNumbers<T>(int count, bool startAtZero = false) where T : INumber<T> {
		if (startAtZero) {
			yield return T.Zero;
			count--;
		}
		for (int n = 1; n <= count; n++) {
			yield return TriangularNumber<T>(n);
		}
		;
	}

	/// <summary>
	/// Produces triangular numbers while a predicate is satisfied.
	/// </summary>
	/// <typeparam name="T">The numeric type.</typeparam>
	/// <param name="predicate">Determines whether the next triangular number is included.</param>
	/// <param name="startAtZero">Whether to include zero before the positive triangular numbers.</param>
	/// <returns>The sequence of triangular numbers satisfying the predicate.</returns>
	public static IEnumerable<T> TriangularNumbersWhile<T>(Predicate<T> predicate, bool startAtZero = false) where T : INumber<T> {
		if (startAtZero) {
			yield return T.Zero;
		}

		int n = 1;
		while (true) {
			T triangularNumber = TriangularNumber<T>(n++);

			if (!predicate(triangularNumber)) {
				break;
			}

			yield return triangularNumber;
		}
	}

	public static IEnumerable<T> TriangularNumbersUntil<T>(Predicate<T> until, bool startAtZero = false) where T : INumber<T> {
		return TriangularNumbersWhile<T>(n => !until(n), startAtZero);
	}

	/// <summary>
	/// Returns a sequence of triangular numbers.
	/// </summary>
	/// <param name="count">The number of triangular numbers to return.</param>
	/// <param name="startAtZero">Whether the sequence starts with zero or one.</param>
	/// <returns>An <see cref="IEnumerable{T}"/> containing the requested triangular numbers.</returns>
	public static IEnumerable<int> TriangularNumbers(int count, bool startAtZero = false)
		=> TriangularNumbers<int>(count, startAtZero);

	/// <summary>
	/// Returns the triangular number for the specified integer.
	/// </summary>
	/// <typeparam name="T">The numeric type used for the result.</typeparam>
	/// <param name="n">The integer whose triangular number is calculated.</param>
	/// <returns>The sum of all integers from 1 through <paramref name="n"/>.</returns>
	public static T TriangularNumber<T>(int n) where T : INumber<T>
			=> (T.CreateChecked(1) + T.CreateChecked(n)) * T.CreateChecked(n) / T.CreateChecked(2);

	/// <summary>
	/// Calculates the triangular number for a specified position.
	/// </summary>
	/// <param name="n">The position in the sequence.</param>
	/// <returns>The sum of all integers from 1 through n.</returns>
	public static int TriangularNumber(int n) => (1 + n) * n / 2;


	//public static int TriangularNumber(int n) =>
	//	n switch {
	//		< 0 => throw new ArgumentException($"n must be a positive integer: n={n}"),
	//		0 => 0,
	//		1 => 1,
	//		_ => n + TriangularNumber(n - 1)
	//	};




	public static IEnumerable<long> FactorialNumbers(int count)
		=> Enumerable.Range(1, count).Select(n => Factorial(n));

	public static long Factorial(int n)
		=> Enumerable.Range(1, n).Aggregate(1L, (p, item) => p * item);




	public static IEnumerable<long> FibonacciNumbers(int count) {
		long prev = -1;
		long next = 1;
		for (int n = 1; n <= count; n++) {
			long sum = prev + next;
			prev = next;
			next = sum;
			yield return sum;
		}
		;
	}

	public static long Fibonacci(int n) {
		long prev = -1;
		long next = 1;
		long sum = 0;
		for (int i = 1; i <= n; i++) {
			sum = prev + next;
			prev = next;
			next = sum;
		}
		;
		return sum;
	}
}

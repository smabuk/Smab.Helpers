namespace Smab.Helpers.Tests.GridHelperTests;

public class TryGetCell {

	private static readonly char[,] INPUT = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".To2dArray(5);

	[Theory]
	[InlineData(0, 0, true, 'A')]
	[InlineData(1, 1, true, 'G')]
	[InlineData(4, 3, true, 'T')]
	[InlineData(6, 6, false)]
	public void TryGetCell_Should_Have(int X, int Y, bool isInBounds, char expected = ' ') {
		bool inBounds = INPUT.TryGetCell(X, Y, out Cell<char> actual);
		inBounds.ShouldBe(isInBounds);
		if (inBounds) {
			actual.Value.ShouldBe(expected);
			actual.Index.ShouldBe(new Point(X, Y));
		}
	}
}

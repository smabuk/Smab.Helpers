namespace Smab.Helpers;

public static partial class ArrayHelpers {

	extension<T>(Grid<T> grid) {
		public Cell<T> GetCell(int col, int row) => new(new Point(col, row), grid[col, row]);
		public Cell<T> GetCell(Point point) => new(point, grid[point]);
		public Cell<T> GetCell((int X, int Y) point) => new(new Point(point.X, point.Y), grid[point]);
		public Cell<T> GetCell(Index colIndex, Index rowIndex) => new(new Point(colIndex.GetOffset(grid.ColsCount), rowIndex.GetOffset(grid.RowsCount)), grid[colIndex, rowIndex]);
		public Cell<T> GetCell(int col, Index rowIndex) => new(new Point(col, rowIndex.GetOffset(grid.RowsCount)), grid[col, rowIndex]);
		public Cell<T> GetCell(Index colIndex, int row) => new(new Point(colIndex.GetOffset(grid.ColsCount), row), grid[colIndex, row]);
	}

	extension<T>(T[,] array) {
		public Cell<T> GetCell(int col, int row) => new(new Point(col, row), array[col, row]);
		public Cell<T> GetCell(Point point) => new(point, array[point.X, point.Y]);
		public Cell<T> GetCell((int X, int Y) point) => new(new Point(point.X, point.Y), array[point.X, point.Y]);
		public Cell<T> GetCell(Index colIndex, Index rowIndex) => new(new Point(colIndex.GetOffset(array.GetLength(0)), rowIndex.GetOffset(array.GetLength(1))), array[colIndex.GetOffset(array.GetLength(0)), rowIndex.GetOffset(array.GetLength(1))]);
		public Cell<T> GetCell(int col, Index rowIndex) => new(new Point(col, rowIndex.GetOffset(array.GetLength(1))), array[col, rowIndex.GetOffset(array.GetLength(1))]);
		public Cell<T> GetCell(Index colIndex, int row) => new(new Point(colIndex.GetOffset(array.GetLength(0)), row), array[colIndex.GetOffset(array.GetLength(0)), row]);
	}
}

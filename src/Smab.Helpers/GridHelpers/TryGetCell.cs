namespace Smab.Helpers;

public static partial class ArrayHelpers {

	extension<T>(Grid<T> grid) {
		/// <summary>
		/// Gets the cell at the specified coordinates.
		/// </summary>
		/// <param name="x">The x-coordinate of the cell.</param>
		/// <param name="y">The y-coordinate of the cell.</param>
		/// <param name="cell">When this method returns, contains the cell at the specified coordinates if found; otherwise, the default value.</param>
		/// <returns><see langword="true"/> if the coordinates are within the grid bounds; otherwise, <see langword="false"/>.</returns>
		public bool TryGetCell(int x, int y, out Cell<T> cell) {
			cell = default!;
			if (grid.IsOutOfBounds(x, y)) {
				return false;
			}
			cell = new(new(x,y), grid[x, y]);
			return true;
		}

		/// <summary>
		/// Gets the cell at the specified point.
		/// </summary>
		/// <param name="point">The coordinates of the cell.</param>
		/// <param name="cell">When this method returns, contains the cell at the specified point if successful; otherwise, the default value.</param>
		/// <returns><see langword="true"/> if the point is within the grid; otherwise, <see langword="false"/>.</returns>
		public bool TryGetCell((int X, int Y) point, out Cell<T> cell) {
			cell = default!;
			if (grid.IsOutOfBounds(point.X, point.Y)) {
				return false;
			}
			cell = new(new(point.X, point.Y), grid[point.X, point.Y]);
			return true;
		}

		/// <summary>
		/// Attempts to retrieve the cell at the specified point.
		/// </summary>
		/// <param name="point">The coordinates of the cell to retrieve.</param>
		/// <param name="cell">When this method returns, contains the cell at the specified point if it exists; otherwise, the default value.</param>
		/// <returns><see langword="true"/> if the point is within the grid and the cell exists; otherwise, <see langword="false"/>.</returns>
		public bool TryGetCell(Point point, out Cell<T> cell) {
			cell = default!;
			if (grid.IsOutOfBounds(point.X, point.Y)) {
				return false;
			}
			cell = new(new(point.X, point.Y), grid[point.X, point.Y]);
			return true;
		}
	}

	extension<T>(T[,] array) {
		/// <summary>
		/// Gets the cell at the specified coordinates.
		/// </summary>
		/// <param name="x">The x-coordinate of the cell.</param>
		/// <param name="y">The y-coordinate of the cell.</param>
		/// <param name="cell">When this method returns, contains the cell at the specified coordinates if found; otherwise, the default value.</param>
		/// <returns><see langword="true"/> if the coordinates are within the array bounds; otherwise, <see langword="false"/>.</returns>
		public bool TryGetCell(int x, int y, out Cell<T> cell) {
			cell = default!;
			if (array.IsOutOfBounds(x, y)) {
				return false;
			}

			cell = new(new(x, y), array[x, y]);
			return true;
		}

		/// <summary>
		/// Attempts to retrieve the cell at the specified point.
		/// </summary>
		/// <param name="point">The coordinates of the cell.</param>
		/// <param name="cell">When this method returns, contains the cell at the specified point if found; otherwise, the default value.</param>
		/// <returns><see langword="true"/> when the point is within the grid bounds; otherwise, <see langword="false"/>.</returns>
		public bool TryGetCell((int X, int Y) point, out Cell<T> cell) {
			cell = default!;
			if (array.IsOutOfBounds(point.X, point.Y)) {
				return false;
			}

			cell = new(new(point.X, point.Y), array[point.X, point.Y]);
			return true;
		}

		/// <summary>
		/// Attempts to get the cell at the specified point.
		/// </summary>
		/// <param name="point">The location of the cell to retrieve.</param>
		/// <param name="cell">When this method returns, contains the cell at the specified point if found; otherwise, the default value.</param>
		/// <returns><see langword="true"/> if the point is within bounds and the cell was retrieved; otherwise, <see
		/// langword="false"/>.</returns>
		public bool TryGetCell(Point point, out Cell<T> cell) {
			cell = default!;
			if (array.IsOutOfBounds(point.X, point.Y)) {
				return false;
			}

			cell = new(new(point.X, point.Y), array[point.X, point.Y]);
			return true;
		}
	}
}

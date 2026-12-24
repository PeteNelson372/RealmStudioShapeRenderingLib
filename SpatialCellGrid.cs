using SkiaSharp;
using System.Collections.ObjectModel;

namespace RealmStudioShapeRenderingLib
{
    /// <summary>
    /// Represents a spatial partition of a rectangular map.
    ///
    /// The grid owns the SpatialCell instances and their boundary paths.
    /// Disposing the grid disposes all cell boundary paths.
    /// </summary>
    public sealed class SpatialCellGrid : IDisposable
    {
        private readonly List<SpatialCell> _cells;
        private readonly ReadOnlyCollection<SpatialCell> _readOnlyCells;

        private readonly Dictionary<string, SpatialCell> _cellsById;

        private bool _disposed;

        /// <summary>
        /// All cells belonging to this grid.
        /// </summary>
        public IReadOnlyList<SpatialCell> Cells => _readOnlyCells;

        /// <summary>
        /// Width of the map represented by this grid.
        /// </summary>
        public int MapWidth { get; }

        /// <summary>
        /// Height of the map represented by this grid.
        /// </summary>
        public int MapHeight { get; }

        /// <summary>
        /// Rectangular bounds of the map.
        /// </summary>
        public SKRect MapBounds { get; }

        /// <summary>
        /// Indicates whether elevation statistics were calculated
        /// for the cells.
        /// </summary>
        public bool HasElevationData { get; }

        /// <summary>
        /// Number of cells in the grid.
        /// </summary>
        public int Count => _cells.Count;

        /// <summary>
        /// Creates a spatial cell grid from an already generated
        /// collection of cells.
        /// </summary>
        public SpatialCellGrid(
            int mapWidth,
            int mapHeight,
            IEnumerable<SpatialCell> cells,
            bool hasElevationData)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mapWidth);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mapHeight);

            ArgumentNullException.ThrowIfNull(cells);

            MapWidth = mapWidth;
            MapHeight = mapHeight;

            MapBounds = new SKRect(
                0,
                0,
                mapWidth,
                mapHeight);

            HasElevationData = hasElevationData;

            _cells = cells.ToList();

            _readOnlyCells = _cells.AsReadOnly();

            _cellsById = new Dictionary<string, SpatialCell>(
                _cells.Count,
                StringComparer.Ordinal);

            foreach (SpatialCell cell in _cells)
            {
                ArgumentNullException.ThrowIfNull(cell);

                if (string.IsNullOrWhiteSpace(cell.Id))
                {
                    throw new ArgumentException(
                        "A spatial cell has an invalid ID.",
                        nameof(cells));
                }

                if (!_cellsById.TryAdd(cell.Id, cell))
                {
                    throw new ArgumentException(
                        $"Duplicate spatial cell ID: {cell.Id}",
                        nameof(cells));
                }
            }
        }

        /// <summary>
        /// Finds a cell by its GUID string ID.
        /// </summary>
        public SpatialCell? FindCellById(string id)
        {
            ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(id))
                return null;

            return _cellsById.TryGetValue(id, out SpatialCell? cell)
                ? cell
                : null;
        }

        /// <summary>
        /// Returns the neighboring cells of the specified cell.
        /// Unknown neighbor IDs are ignored.
        /// </summary>
        public IReadOnlyList<SpatialCell> GetNeighbors(string cellId)
        {
            ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(cellId))
                return Array.Empty<SpatialCell>();

            if (!_cellsById.TryGetValue(cellId, out SpatialCell? cell))
                return Array.Empty<SpatialCell>();

            List<SpatialCell> neighbors = [];

            foreach (string neighborId in cell.NeighborIds)
            {
                if (_cellsById.TryGetValue(
                    neighborId,
                    out SpatialCell? neighbor))
                {
                    neighbors.Add(neighbor);
                }
            }

            return neighbors.AsReadOnly();
        }

        /// <summary>
        /// Releases the boundary paths owned by this grid.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            foreach (SpatialCell cell in _cells)
            {
                cell.Boundary?.Dispose();
            }

            _cells.Clear();
            _cellsById.Clear();

            _disposed = true;
        }

        private void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }
    }
}
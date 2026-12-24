using SkiaSharp;

namespace RealmStudioShapeRenderingLib
{
    public class SpatialCell
    {
        public string Id { get; internal set; } = Guid.NewGuid().ToString();

        public SKPoint Site { get; internal set; }

        public SKPoint Centroid { get; internal set; }

        public SKPath Boundary { get; internal set; } = new();

        public SpatialCellType CellType { get; internal set; }

        public string? LandformId { get; internal set; }

        public float? AverageElevation { get; internal set; }

        public float? MinimumElevation { get; internal set; }

        public float? MaximumElevation { get; internal set; }

        public IReadOnlyList<string> NeighborIds { get; internal set; } = [];
    }

    public enum SpatialCellType
    {
        Land,
        Ocean
    }
}

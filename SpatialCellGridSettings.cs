namespace RealmStudioShapeRenderingLib
{
    public class SpatialCellGridSettings
    {
        public float LandSiteDensity { get; set; } = 25.0f; // Target number of sites per 10K square units

        public float OceanSiteDensity { get; set; } = 15.0f; // Target number of sites per 10K square units

        public float CoastalDensityMultiplier { get; set; } = 2.5f; // Multiplier applied near coastlines

        public float MinimumSiteSpacing { get; set; } = 0.0f; // Minimum distance between sites, in map coordinates

        public int RandomSeed { get; set; } = 12345; // Seed for reproducible site placemen
    }
}

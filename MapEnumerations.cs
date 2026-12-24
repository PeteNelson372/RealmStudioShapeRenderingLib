/**************************************************************************************************************************
* Copyright 2024, Peter R. Nelson
*
* This file is part of the RealmStudio application. The RealmStudio application is intended
* for creating fantasy maps for gaming and world building.
*
* RealmStudio is free software: you can redistribute it and/or modify it under the terms
* of the GNU General Public License as published by the Free Software Foundation,
* either version 3 of the License, or (at your option) any later version.
*
* This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY;
* without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
* See the GNU General Public License for more details.
*
* You should have received a copy of the GNU General Public License along with this program.
* The text of the GNU General Public License (GPL) is found in the LICENSE.txt file.
* If the LICENSE.txt file is not present or the text of the GNU GPL is not present in the LICENSE.txt file,
* see https://www.gnu.org/licenses/.
*
* For questions about the RealmStudio application or about licensing, please email
* support@brookmonte.com
*
***************************************************************************************************************************/
using System.ComponentModel;
using System.Reflection;

namespace RealmStudioShapeRenderingLib
{
    public enum MapDrawingMode
    {
        None,
        OceanPaint,
        OceanErase,
        LandPaint,
        LandErase,
        LandColor,
        LandColorErase,
        WaterPaint,
        WaterErase,
        WaterColor,
        WaterColorErase,
        LakePaint,
        RiverPaint,
        RiverEdit,
        ColorSelect,
        LandformSelect,
        LandformHeightMapSelect,
        RealmAreaSelect,
        RealmLassoSelect,
        WaterFeatureSelect,
        PathSelect,
        PathPaint,
        PathEdit,
        SymbolSelect,
        SymbolPlace,
        SymbolErase,
        SymbolMove,
        SymbolColor,
        LabelSelect,
        DrawLabel,
        DrawArcLayoutPath,
        DrawFreeformLayoutPath,
        DrawStraightLayoutPath,
        DrawBox,
        PlaceWindrose,
        SelectMapScale,
        DrawMapMeasure,
        RegionSelect,
        RegionPaint,
        HeightMapPaint,
        MapHeightIncrease,
        MapHeightDecrease,
        MapHeightSmooth,
        DrawingSelect,
        DrawingLine,
        DrawingPaint,
        DrawingRectangle,
        DrawingEllipse,
        DrawingPolygon,
        DrawingStamp,
        DrawingText,
        DrawingErase,
        DrawingRoundedRectangle,
        DrawingTriangle,
        DrawingRightTriangle,
        DrawingDiamond,
        DrawingPentagon,
        DrawingHexagon,
        DrawingArrow,
        DrawingFivePointStar,
        DrawingSixPointStar,
        DrawingPixelEdit,
        InteriorSelect,
        InteriorFloorPaint,
        InteriorFloorErase,
        InteriorWallDraw,
        InteriorWallEdit,
        InteriorWallErase,
        ShapeSelect,
        AreaSelection,
        ImportLandforms,
        SelectImportRegions,
        TraceImportRegion,
    }

    public enum PerimeterPipelineType
    {
        Extraction,
        Refinement
    }

    public enum ImportRegionSource
    {
        Automatic,
        User
    }

    public enum ImportRegionState
    {
        Proposed,
        Accepted,
        Committed,
    }

    public enum WorldRotationDirection
    {
        Prograde,
        Retrograde
    }

    public enum LandGradientDirection
    {
        None,
        DarkToLight,
        LightToDark
    }

    public enum LandformCoastlineStyle
    {
        [Description("None")]
        None = 0,
        [Description("Uniform Band")]
        UniformBand,
        [Description("Uniform Blend")]
        UniformBlend,
        [Description("Uniform Outline")]
        UniformOutline,
        [Description("Three-Tiered")]
        ThreeTiered,
        [Description("Ripple Pattern")]
        RipplePattern,
        [Description("Dash Pattern")]
        DashPattern,
        [Description("Hatch Pattern")]
        HatchPattern,
        [Description("User Defined")]
        UserDefined
    }


    public enum BrushBehavior
    {
        Continuous,
        Stamp
    }

    public enum BrushPixelMode
    {
        Density,    // grayscale brush tinted with selected color
        Color       // RGBA brush uses its own colors
    }

    public enum BrushSelectionMode
    {
        Single,
        Random,
        Sequential,
        Directional
    }

    public enum WaterFeatureType
    {
        NotSet,
        Lake,
        River,
        Other
        // could define other types, like swamp, canal, inland sea, etc.
    }

    public enum ColorPaletteType
    {
        SymbolColors,
        LandformColors,
        WaterFeatureColors,
        OceanColors,
    }

    public enum AlignmentType
    {
        Left,
        Center,
        Right,
        Top,
        Middle,
        Bottom,
        Path,
        Distribute,
    }

    public enum PlacementStrategy
    {
        None,
        Even,
        Fixed,
        Random,
    }

    public enum PathType
    {
        SolidLinePath,
        DottedLinePath,
        DashedLinePath,
        DashDotLinePath,
        DashDotDotLinePath,
        DoubleSolidBorderPath,
        ChevronLinePath,
        LineAndDashesPath,
        ShortIrregularDashPath,
        ThickSolidLinePath,
        SolidBlackBorderPath,
        BorderedGradientPath,
        BorderedLightSolidPath,
        BearTracksPath,
        BirdTracksPath,
        FootprintsPath,
        RailroadTracksPath,
        TexturedPath,
        BorderAndTexturePath,
        RoundTowerWall,
        SquareTowerWall,
        SolidWall,
    }

    public enum LineJoinType
    {
        Miter,
        Bevel,
        Round
    }

    public enum ParallelDirection
    {
        Above,
        Below
    }

    public enum SymbolFileFormat
    {
        NotSet,
        PNG,
        JPG,
        BMP,
        Vector
    }

    public enum MapSymbolType
    {
        NotSet,
        Structure,
        Vegetation,
        Terrain,
        Marker,
        Other
    }

    public enum MapSymbolBaseColorType
    {
        NotSet,
        GrayScale,
        RGBMask,
        FullColor,
    }

    public enum ComponentMoveDirection
    {
        Up, Down, Left, Right
    }

    public enum ZOrderMoveType
    {
        ForwardOne,
        BackwardOne,
        ForwardStep,
        BackwardStep,
        ToTop,
        ToBottom,
        AboveNextOverlap,
        BelowNextOverlap,
        AboveAllOverlaps,
        BelowAllOverlaps
    }

    public enum LabelTextAlignment
    {
        AlignLeft,
        AlignCenter,
        AlignRight
    }

    public enum MapGridType
    {
        NotSet,
        Square,
        FlatHex,
        PointedHex
    }

    public enum ScaleNumbersDisplayLocation
    {
        None,
        Ends,
        EveryOther,
        All
    }

    public enum GeneratedLandformType
    {
        NotSet,
        Region,
        Continent,
        Island,
        Archipelago,
        Atoll,
        World,
        Icecap
    }

    public enum WorldGenerationPreset
    {
        NotSet,

        Temperate,      // Moderate average temperature
        Tropical,       // Warm average temperature
        Desert,         // Dry climate, limited surface water
        Arctic,          // Very cold average temperature

        LandWorld,      // High proportion of land
        WaterWorld,     // High proportion of water
        OceanWorld      // Extremely high proportion of ocean
    }

    public enum LandformDensity
    {
        NotSet,
        Sparse,
        Moderate,
        Dense
    }

    /// <summary>
    /// Identifies the current phase of realm generation.
    /// Additional phases can be added as the generation pipeline grows.
    /// </summary>
    public enum WorldGenerationPhase
    {
        Preparing,
        WorldLayout,
        LandformGeneration,
        HeightmapGeneration,
        RegionGeneration,
        BiomeGeneration,
        CultureGeneration,
        Finalization
    }

    public enum LandformTerrainType
    {
        Unclassified,
        Continent,
        Island,
        ArchipelagoIsland,
        AtollIsland,
        CoastalIsland,
        NorthernIcecap,
        SouthernIcecap
    }

    /// <summary>
    /// Describes the broad morphological family of an individual mountain.
    /// This is generation metadata, not a geological simulation.
    /// </summary>
    public enum MountainType
    {
        FaultBlock,
        Stratovolcano,
        CinderCone,
        ShieldVolcano,
        Dome
    }

    public enum KoppenClimateType
    {
        [Description("Not Set")] NotSet,
        [Description("Af")] TropicalRainforest,
        [Description("Am")] TropicalMonsoon,
        [Description("Aw")] TropicalSavannaHumidSummer,
        [Description("As")] TropicalSavannaDrySummer,
        [Description("BWh")] HotDesert,
        [Description("BWk")] ColdDesert,
        [Description("BSh")] HotSteppe,
        [Description("BSk")] ColdSteppe,
        [Description("Cfa")] HumidSubtropical,
        [Description("Cfb")] TemperateOceanic,
        [Description("Cfc")] SubpolarOceanic,
        [Description("Csa")] MediterraneanHotSummer,
        [Description("Csb")] MediterraneanWarmSummer,
        [Description("Csc")] MediterraneanColdSummer,
        [Description("Cwa")] MonsoonHumidSubtropical,
        [Description("Cwb")] SubtropicalHighland,
        [Description("Cwc")] ColdSubtropicalHighland,
        [Description("Dfa")] ContinentalHumidHotSummer,
        [Description("Dfb")] ContinentalHumidWarmSummer,
        [Description("Dfc")] Subarctic,
        [Description("Dfd")] ExtremeSubarctic,
        [Description("Dsa")] ContinentalMediterraneanHotSummer,
        [Description("Dsb")] ContinentalMediterraneanWarmSummer,
        [Description("Dsc")] ContinentalMediterraneanColdSummer,
        [Description("Dsd")] ContinentalMediterraneanVeryColdSummer,
        [Description("Dwa")] ContinentalMonsoonHotSummer,
        [Description("Dwb")] ContinentalMonsoonWarmSummer,
        [Description("Dwc")] SubarcticMonsoon,
        [Description("Dwd")] ExtremeSubarcticMonsoon,
        [Description("ET")] Tundra,
        [Description("EF")] PolarIcecap
    }

    public enum RealmCreationOperation
    {
        NotSet,
        CreateMap,
        CreateProject,
        ResizeMap,
        DetailMap,
    }

    public enum RealmMapType
    {
        [Description("Not Set")]
        NotSet,
        [Description("World")]
        World,
        [Description("Region")]
        Region,
        [Description("City")]
        City,
        [Description("Other Realm Type")]
        Other,
        [Description("Interior Floor")]
        InteriorFloor,
        [Description("Dungeon Level")]
        DungeonLevel,
        [Description("Ship Deck")]
        ShipDeck,
        [Description("Solar System Body")]
        SolarSystemBody
    }

    public enum RealmProjectType
    {
        [Description("Not Set")]
        NotSet,
        [Description("World")]
        World,
        [Description("Region")]
        Region,
        [Description("City")]
        City,
        [Description("Interior")]
        Interior,
        [Description("Dungeon")]
        Dungeon,
        [Description("Solar System")]
        SolarSystem,
        [Description("Ship")]
        Ship,
        [Description("Other Realm Type")]
        Other,
    }

    public enum CelestialBodyType
    {
        [Description("Sun")]
        Sun,

        [Description("Terrestrial Planet")]
        TerrestrialPlanet,

        [Description("Nebula")]
        Nebula,

        [Description("Gas Giant")]
        GasGiant,

        [Description("Corona")]
        Corona,

        [Description("Black Hole")]
        BlackHole,

        /*  Future Orbital Body Types *
        [Description("Artificial Satellite")]
        ArtificialSatellite,

        [Description("Asteroid Belt")]
        AsteroidBelt
        */
    }

    public enum CelestialBodyRendererType
    {
        None,
        Sun,
        Planet,
        BlackHole,
        Nebula,
        Corona,
    }

    public enum CelestialBodyAnimationType
    {
        None,
        BasicRotation,
        SolarActivity,
        AtmosphereTurbulenceActivity,
        RingTurbulenceActivity,
        BlackHoleActivity,
        NebulaActivity
    }

    public enum CelestialBodyAttachmentType
    {
        CloudLayer,
        PlanetaryRings,
        GasCloud,
        ParticleSystem
    }

    public enum CelestialTextureSourceType
    {
        None,
        RealmMap,
        Asset,
        BitmapFile,
        Procedural
    }

    public enum MapObjectType
    {
        Realm,
        Map,
        Landform,
        WaterSystem,
        WaterFeature,
        Lake,
        River,
        MapPath,
        Region,
        Symbol,
        CelestialBody,
    }

    public enum MessageDialogResult
    {
        None,

        OK,
        Cancel,

        Yes,
        No,

        Abort,
        Retry,
        Ignore,

        Delete,

        Restore,
        Import
    }

    public enum RealmMeasurementUnits
    {
        NotSet,
        Metric,
        USCustomary
    }

    public enum MapDistanceUnit
    {
        [Description("Centimeters")]
        Centimeters,
        [Description("Inches")]
        Inches,
        [Description("Feet")]
        Feet,
        [Description("Yards")]
        Yards,
        [Description("Meters")]
        Meters,
        [Description("Kilometers")]
        Kilometers,
        [Description("Miles")]
        Miles,
        [Description("Astronomical Units (AU)")]
        AstronomicalUnits,
        [Description("Light Years")]
        LightYears,
        [Description("Parsecs")]
        Parsecs
    }

    public enum RealmMapExportFormat
    {
        NotSet,
        PNG,
        JPG,
        BMP,
        GIF,
    }

    public enum RealmExportType
    {
        NotSet,
        BitmapImage,
        UpscaledImage,
        MapLayers,
        Heightmap,
        HeightMap3DModel,
        RealmStudioMapXml
    }

    /// <summary>
    /// Enumeration of Panose Font Family Types.  These can be used for
    /// determining the similarity of two fonts or for detecting non-character
    /// fonts like WingDings.
    /// </summary>
    public enum PanoseFontFamilyTypes : int
    {
        /// <summary>
        ///  Any
        /// </summary>
        PanAny = 0,
        /// <summary>
        /// No Fit
        /// </summary>
        PanNoFit = 1,
        /// <summary>
        /// Text and Display
        /// </summary>
        PanFamilyTextDisplay = 2,
        /// <summary>
        /// Script
        /// </summary>
        PanFamilyScript = 3,
        /// <summary>
        /// Decorative
        /// </summary>
        PanFamilyDecorative = 4,
        /// <summary>
        /// Pictorial                      
        /// </summary>
        PanFamilyPictorial = 5
    }

    public enum ResizeMapAnchorPoint
    {
        TopLeft,
        TopCenter,
        TopRight,
        Center,
        CenterLeft,
        CenterRight,
        CenterZoomed,
        BottomLeft,
        BottomCenter,
        BottomRight,
        DetailMap
    }

    public enum VignetteShapeType
    {
        Oval,
        Rectangle
    }

    public enum ModelViewDirection
    {
        Front,
        Back,
        Left,
        Right,
        Top,
        Bottom,
    }

    public enum ModelUpDirection
    {
        XUp,
        YUp,
        ZUp,
    }

    public enum CameraProjection
    {
        Perspective,
        Orthographic
    }

    public enum DrawingFillType
    {
        None,
        Color,
        Texture,
    }

    public enum DrawnComponentType
    {
        NotSet,
        Erase,
        Line,
        Paint,
        Rectangle,
        Ellipse,
        Polygon,
        Stamp,
        Text
    }

    public enum AssetType
    {
        None,
        Box,
        Brush,
        ColorPalette,
        HeightMapPalette,       // hypsometric color palette for height maps
        Frame,
        Icon,
        LabelPreset,
        NameGenerator,
        ShapingFunction,
        Stamp,
        Symbol,
        BackgroundTexture,
        CloudTexture,
        FloorTexture,
        HatchTexture,
        LandTexture,
        PathTexture,
        PlanetTexture,
        StarfieldTexture,
        StarTexture,
        WallTexture,
        WaterTexture,
        Theme,
        Vector,
    }

    public enum AssetRenderModel
    {
        Stamp,        // drawn once at a position
        Tiled,        // repeated fill
        NinePatch,    // scalable frame / box
        Stretch,      // stretched bitmap
        Vector,       // SVG / vector render
        Procedural    // code-driven
    }

    public enum EditorMouseButton
    {
        None,
        Left,
        Middle,
        Right
    }

    public enum TransformHandle
    {
        None,
        Move,
        TopLeft,
        TopRight,
        BottomRight,
        BottomLeft,
        Top,
        Right,
        Bottom,
        Left,
        Rotate,
        ZForward,
        ZBackward,
        ZTop,
        ZBottom
    }

    [Flags]
    public enum InputModifiers
    {
        None = 0,
        Control = 1 << 0,
        Shift = 1 << 1,
        Alt = 1 << 2
    }

    public static class EnumerationExtensions
    {
        public static string? GetDescription(this Enum value)
        {
            Type type = value.GetType();
            string? name = Enum.GetName(type, value);
            if (name != null)
            {
                FieldInfo? field = type.GetField(name);
                if (field != null)
                {
                    if (Attribute.GetCustomAttribute(field,
                             typeof(DescriptionAttribute)) is DescriptionAttribute attr)
                    {
                        return attr.Description;
                    }
                }

                return name;
            }

            return null;
        }
    }
}

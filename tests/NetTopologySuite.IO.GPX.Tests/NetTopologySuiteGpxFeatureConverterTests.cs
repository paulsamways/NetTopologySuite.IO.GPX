using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using Xunit;

namespace NetTopologySuite.IO
{
    public sealed class NetTopologySuiteGpxFeatureConverterTests
    {
        [Fact]
        public void ToGpxTrackShouldPreserveElevation()
        {
            // Arrange
            var lineString = new LineString([
                new CoordinateZ(0, 0, 0),
                new CoordinateZ(1, 1, 100),
                new CoordinateZ(2, 2, 200),
            ]);
            var multiLineString = new MultiLineString(new[] { lineString });
            var feature = new Feature(multiLineString, new AttributesTable());

            // Act
            var track = NetTopologySuiteGpxFeatureConverter.ToGpxTrack(feature);

            // Assert
            var segment = Assert.Single(track.Segments);
            for (int i = 0; i < segment.Waypoints.Count; i++)
            {
                var waypoint = segment.Waypoints[i];

                Assert.Equal(i, waypoint.Latitude.Value);
                Assert.Equal(i, waypoint.Longitude.Value);

                Assert.NotNull(waypoint.ElevationInMeters);
                Assert.Equal(i * 100, waypoint.ElevationInMeters.Value);
            }
        }

        [Fact]
        public void ToGpxTrackShouldNotRequireElevation()
        {
            // Arrange
            var lineString = new LineString([
                new Coordinate(0, 0),
                new Coordinate(1, 1),
                new Coordinate(2, 2),
            ]);
            var multiLineString = new MultiLineString(new[] { lineString });
            var feature = new Feature(multiLineString, new AttributesTable());

            // Act
            var track = NetTopologySuiteGpxFeatureConverter.ToGpxTrack(feature);

            // Assert
            var segment = Assert.Single(track.Segments);
            for (int i = 0; i < segment.Waypoints.Count; i++)
            {
                var waypoint = segment.Waypoints[i];

                Assert.Equal(i, waypoint.Latitude.Value);
                Assert.Equal(i, waypoint.Longitude.Value);

                Assert.Null(waypoint.ElevationInMeters);
            }
        }

        [Fact]
        public void ToGpxRouteShouldPreserveElevation()
        {
            // Arrange
            var lineString = new LineString([
                new CoordinateZ(0, 0, 0),
                new CoordinateZ(1, 1, 100),
                new CoordinateZ(2, 2, 200),
            ]);
            var feature = new Feature(lineString, new AttributesTable());

            // Act
            var route = NetTopologySuiteGpxFeatureConverter.ToGpxRoute(feature);

            // Assert
            for (int i = 0; i < route.Waypoints.Count; i++)
            {
                var waypoint = route.Waypoints[i];

                Assert.Equal(i, waypoint.Latitude.Value);
                Assert.Equal(i, waypoint.Longitude.Value);

                Assert.NotNull(waypoint.ElevationInMeters);
                Assert.Equal(i * 100, waypoint.ElevationInMeters.Value);
            }
        }

        [Fact]
        public void ToGpxRouteShouldNotRequireElevation()
        {
            // Arrange
            var lineString = new LineString([
                new Coordinate(0, 0),
                new Coordinate(1, 1),
                new Coordinate(2, 2),
            ]);
            var feature = new Feature(lineString, new AttributesTable());

            // Act
            var route = NetTopologySuiteGpxFeatureConverter.ToGpxRoute(feature);

            // Assert
            for (int i = 0; i < route.Waypoints.Count; i++)
            {
                var waypoint = route.Waypoints[i];

                Assert.Equal(i, waypoint.Latitude.Value);
                Assert.Equal(i, waypoint.Longitude.Value);

                Assert.Null(waypoint.ElevationInMeters);
            }
        }
    }
}

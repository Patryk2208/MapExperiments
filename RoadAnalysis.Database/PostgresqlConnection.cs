using Npgsql;
using Mapsui;
using Mapsui.Layers;
using Mapsui.Nts;
using Mapsui.Projections;
using Mapsui.Styles;
using NetTopologySuite.IO;

namespace RoadAnalysis.Database;

public class PostgresqlConnection : IDisposable
{
    private const string _connectionString = "Host=localhost;Database=osmGeo;Username=patryk;Password=qaz123sql";
    public NpgsqlConnection Connection { get; private set; }

    public PostgresqlConnection()
    {
        Connection = new NpgsqlConnection(_connectionString);
        Connection.Open();
    }

    public List<IFeature> PointQuery(string query)
    {
        var nodes = new List<IFeature>();
        var wkbReader = new WKBReader();
        using var cmd = new NpgsqlCommand(query, Connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var wkb = (byte[])reader["geom"];
            var geometry = wkbReader.Read(wkb);
            
            if (geometry is NetTopologySuite.Geometries.Point point)
            {
                var feature = new PointFeature(point.X, point.Y);
                nodes.Add(feature);
            }
        }
        return nodes;
    }

    public List<IFeature> LineQuery(string query)
    {
        var lines = new List<IFeature>();
        var wkbReader = new WKBReader();
        using var cmd = new NpgsqlCommand(query, Connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var wkb = (byte[])reader["way"];
            var geometry = wkbReader.Read(wkb);
            
            if (geometry is NetTopologySuite.Geometries.LineString linestring)
            {
                var feature = new GeometryFeature()
                {
                    Geometry = linestring
                };
                lines.Add(feature);
            }
        }
        return lines;
    }

    public void Dispose()
    {
        Connection.Close();
        Connection.Dispose();
    }
}
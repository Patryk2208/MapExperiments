using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Mapsui;
using Mapsui.Layers;
using Mapsui.Providers;
using Mapsui.Styles;
using Mapsui.UI.Avalonia;
using NetTopologySuite.Geometries;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mapsui.Tiling.Layers;
using NetTopologySuite.Features;
using Color = Mapsui.Styles.Color;
using RoadAnalysis.Caching;
using RoadAnalysis.Database;
using BruTile;
using DynamicData;
using Mapsui.Nts;
using Mapsui.Projections;
using IFeature = Mapsui.IFeature;
using Point = NetTopologySuite.Geometries.Point;

namespace MapVisualization;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        //using var DB = new Database();
        InitializeComponent();
        var mapControl = new MapControl();
        mapControl.Map = CreateMap();
        AddQueriedPoints(mapControl.Map, "SELECT ST_AsBinary(geom) AS geom FROM bike_graph_nodes;");
        AddQueriedLines(mapControl.Map, "SELECT ST_AsBinary(way) AS way FROM bike_graph_edges;");
        Content = mapControl;
    }

    private Map CreateMap()
    {
        var map = new Map();
        
        // Add OSM base layer
        //var osmLayer = new TileLayer(new Mapsui.Providers.BruTile.OpenStreetMapTileSource());
        var osmLayer = Mapsui.Tiling.OpenStreetMap.CreateTileLayer();
        map.Layers.Add(osmLayer);

        return map;
    }

    private void AddQueriedPoints(Map map, string query)
    {
        List<IFeature> queryRes;
        using (var db = new PostgresqlConnection())
        {
            queryRes = db.PointQuery(query);
        }
        
        var layer = new MemoryLayer
        {
            Name = "Intersections",
            Features = queryRes, //DataSource = new MemoryProvider(queriedPoints),
            Style = new VectorStyle { Fill = new Brush(Color.Red) } //new SymbolStyle { Fill = new Brush(Color.Red)}
        };
        map.Layers.Add(layer);
    }

    private void AddQueriedLines(Map map, string query)
    {
        List<IFeature> queryRes;
        using (var db = new PostgresqlConnection())
        {
            queryRes = db.LineQuery(query);
        }
        
        var layer = new MemoryLayer
        {
            Name = "Lines",
            Features = queryRes, //DataSource = new MemoryProvider(queriedPoints),
            Style = new VectorStyle { Line = new Pen(Color.Blue, 2) }
        };
        map.Layers.Add(layer);
    }
    
    private Map AddNodeLayer(Map map, List<CustomNode> nodes)
    {
        // Add nodes layer
        var nodeLayer = new MemoryLayer { Name = "Nodes" };
        var nodeFeatures = new List<IFeature>();
        foreach (var node in nodes)
        {
            var (x, y) = SphericalMercator.FromLonLat(node.Lon, node.Lat);
            var point = new MPoint(x, y);
            nodeFeatures.Add(new PointFeature(point));
        }

        nodeLayer.Features = nodeFeatures;
        var rand = new Random();
        nodeLayer.Style = new SymbolStyle { Fill = new Brush(Color.FromArgb(255, rand.Next(0, 255), rand.Next(0, 255), rand.Next(0, 255))) };
        map.Layers.Add(nodeLayer);
        return map;
    }

    private Map AddWayLayer(Map map, List<CustomWay> ways, Database db)
    {
        // Add ways layer
        var wayLayer = new MemoryLayer { Name = "Ways" };
        var wayFeatures = new List<IFeature>();
        foreach (var way in ways)
        {
            var lineString = new LineString(
                way.WayNodes.ConvertAll(nodeId =>
                {
                    var node = db.GetNode(nodeId);
                    var (x, y) = SphericalMercator.FromLonLat(node.Lon, node.Lat);
                    return new Coordinate(x, y);
                }).ToArray());
            wayFeatures.Add(new GeometryFeature { Geometry = lineString });
        }

        wayLayer.Features = wayFeatures;
        wayLayer.Style = new VectorStyle { Line = new Pen(Color.Blue, 2) };
        map.Layers.Add(wayLayer);
        
        return map;
    }

    private Map AddNodeWayLayer(Map map, string streetName, Database db)
    {
        var nodeList = new List<CustomNode>();
        var ways = db.GetWayByName(streetName);
        foreach (var way in ways)
        {
            foreach (var node in way.WayNodes)
            {
                nodeList.Add(db.GetNode(node));
            }
            map = AddNodeLayer(map, nodeList);
            nodeList.Clear();
        }
        return map;
    }
}
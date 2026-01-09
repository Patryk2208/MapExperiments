using System.Dynamic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using OsmSharp;
using OsmSharp.Streams;
using OsmSharp.Tags;

namespace RoadAnalysis.Caching;
public static class PbfParser
{
    public static void ReadPbf(this PBFOsmStreamSource source)
    {
        int nodeC = 0, wayC = 0, wayL = 0, relationC = 0, otherC = 0;
        foreach (var osm in source)
        {
            if (osm is Node node)
            {
                ++nodeC;
            }
            else if (osm is Way way)
            {
                ++wayC;
                wayL += way.Nodes.Length;
            }
            
            else if (osm is Relation relation)
                ++relationC;
            else
                ++otherC;
        }
        Console.WriteLine($"Found {nodeC} nodes and {wayC} ways at {wayL/wayC} nodes per way and {relationC} relations and {otherC} other");
        /*var first = osmGeo
            .Where(x => x is Node n && n.Tags.Count > 0)
            .Where(x => x.Tags.ContainsKey("name") && x.Tags["name"].Contains('0'))
            .Cast<Node>()
            .Take(100);
        foreach (var item in first)
        {
            Console.WriteLine($"{item.Id}, {item.Tags["name"]}, {item.Latitude}, {item.Longitude}");
            *//*foreach (var keys in item.Tags)
            {
                Console.WriteLine($"{keys.Key}: {keys.Value}");
            }
            Console.WriteLine();*//*
        }*/

        /*var allRoads = _osmGeo
            .Where(x => x is Way w && w.Nodes.Length > 50)
            .Cast<Way>()
            //.Take(100)
            .Count();
        /*foreach (var item in all_roads)
        {
            Console.WriteLine($"{item.Id}, {item.Tags.Count}");
            if(item.Tags.ContainsKey("name"))
                Console.WriteLine(item.Tags["name"]);
            foreach (var node in item.Nodes)
            {
                Console.Write($"{node} ");
            }
            Console.WriteLine();
        }#1#
        Console.WriteLine(allRoads);*/
        /*IEnumerable<Node> nodes = GetStreetByName("Koszykowa");
        foreach (var n in nodes)
        {
            Console.WriteLine(n.ToString());
        }*/
        /*IEnumerable<Way> coords = GetFilteredWays(osmGeo, "name", "Bartycka");
        int count = 0; 
        foreach (var w in coords)
        {
            foreach (var node in w.Nodes)
            {
                Console.WriteLine(node);
            }
            Console.WriteLine();
            ++count;
        }

        Console.WriteLine($"Total way count: {count}");*/
        /*var nodeCount = 0;
        var wayCount = 0;
        var relationCount = 0;
        // Loop through OSM entities
        foreach (var block in source)
        {
            if (block.Type == OsmGeoType.Node) nodeCount++;
            else if (block.Type == OsmGeoType.Way) wayCount++;
            else if (block.Type == OsmGeoType.Relation) relationCount++;
        }
        // Display summary
        Console.WriteLine($"Nodes: {nodeCount}");
        Console.WriteLine($"Ways: {wayCount}");
        Console.WriteLine($"Relations: {relationCount}");*/
        /*var relations = source
            .Where(x => typeof(Relation).IsAssignableFrom(x.GetType()))
            .Cast<Relation?>();
        foreach (var r in relations)
        {
            Console.WriteLine(r?.ToString());
        }*/
    }
    
    /*public static IEnumerable<OsmSharp.Way> GetFilteredWays(this PBFOsmStreamSource osmGeo, string tagKey, string streetName)
    {
        foreach (var geo in osmGeo)
        {
            if (geo is OsmSharp.Way way && way.Tags.ContainsKey(tagKey) && way.Tags[tagKey].Contains(streetName))
            {
                yield return way;
            }
        }
    }*/

    /*public static IEnumerable<OsmSharp.Node> GetStreetByName(this PBFOsmStreamSource osmGeo, string streetName)
    {
        foreach (var item in osmGeo)
        {
            if(item is Way way && way.Tags.ContainsKey("highway") && way.Tags.ContainsKey("name") 
                && way.Tags["name"].Contains(streetName))
            {
                for(int i = 0; i < way.Nodes.Length; ++i)
                    yield return FindNode(osmGeo, way.Nodes[i]);
            }
        }
    }*/

    /*public GeoPoint FindPoint(long NodeName)
    {
        foreach (var item in osmGeo)
        {
            if(item is OsmSharp.Node node && node.Id == NodeName)
            {
                return new GeoPoint(node.Latitude, node.Longitude);
            }
        }
        return new GeoPoint();
    }*/

    /*public static Node FindNode(this PBFOsmStreamSource osmGeo, long nodeName)
    {
        foreach (var item in osmGeo)
        {
            if (item is OsmSharp.Node node && node.Id == nodeName)
            {
                return node;
            }
        }
        return new Node();
    }*/
}

using System.Diagnostics;
using ASD.Graphs;
using OsmSharp;
using OsmSharp.Streams;
using OsmSharp.Tags;
using RoadAnalysis.Algorithms;
using RoadAnalysis.Caching;



namespace RoadAnalysis.Caching.Test;


public class Program
{
    static void Main(string[] args)
    {
        /*string filename = "planet_20.868_52.131_e077dc1b.osm.pbf";
        using var a = File.OpenRead(Directory.GetCurrentDirectory() + 
                                    $"/../../../../../../Geo_data/{filename}");
        PBFOsmStreamSource source = new PBFOsmStreamSource(a);
        using (var DB = new Database(source))
        {
            var nodes = DB.GetWayByName("Bartycka");
            foreach (var node in nodes) 
            {
                foreach (var point in node.WayNodes)
                {
                    Console.WriteLine(point);
                }
            }
        }*/

        var cycle = new CycleFinding();
        cycle.Graph = new Graph<float>(9); //0, 6.1f, 7.9f
        cycle.Graph.AddEdge(0, 1, 1);
        cycle.Graph.AddEdge(0, 2, 1);
        cycle.Graph.AddEdge(0, 3, 1);
        cycle.Graph.AddEdge(2, 1, 1);
        cycle.Graph.AddEdge(2, 4, 1);
        cycle.Graph.AddEdge(3, 4, 1);
        cycle.Graph.AddEdge(1, 5, 1);
        cycle.Graph.AddEdge(2, 5, 1);
        cycle.Graph.AddEdge(4, 5, 1);
        cycle.Graph.AddEdge(4, 6, 1);
        cycle.Graph.AddEdge(5, 7, 1);
        cycle.Graph.AddEdge(6, 7, 1);
        cycle.Graph.AddEdge(6, 8, 1);
        cycle.Graph.AddEdge(7, 8, 1);
        /*cycle.Graph = new Graph<float>(5); //0, 2, 4
        cycle.Graph.AddEdge(0, 1, 1);
        cycle.Graph.AddEdge(1, 2, 1);
        cycle.Graph.AddEdge(2, 3, 1);
        cycle.Graph.AddEdge(2, 4, 1);
        cycle.Graph.AddEdge(3, 4, 1);
        cycle.Graph.AddEdge(4, 0, 1);*/
        /*cycle.Graph = new Graph<float>(8); //0, 8, 8
        cycle.Graph.AddEdge(0, 1, 1);
        cycle.Graph.AddEdge(0, 5, 1);
        cycle.Graph.AddEdge(1, 2, 1);
        cycle.Graph.AddEdge(1, 5, 1);
        cycle.Graph.AddEdge(2, 3, 1);
        cycle.Graph.AddEdge(2, 4, 1);
        cycle.Graph.AddEdge(3, 5, 1);
        cycle.Graph.AddEdge(3, 7, 1);
        cycle.Graph.AddEdge(4, 6, 1);
        cycle.Graph.AddEdge(6, 7, 1);*/
        foreach (var c in cycle.FindPerfectCycle(5, 5, 6))
        {
            foreach (var node in c)
            {
                Console.Write($"{node.node}->");
            }
            Console.WriteLine($"{c[0].node}: {c[^1].distance}");
        }
    }
}

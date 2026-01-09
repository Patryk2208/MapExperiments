using System.Collections.Concurrent;
using OsmSharp;
using OsmSharp.Streams;
using OsmSharp.Tags;


namespace RoadAnalysis.Caching;
public class CustomWay
{
    public long Id { get; set; }
    public List<long> WayNodes = new();
    public string Name { get; set; }

    public CustomWay(Way? newWay)
    {
        ArgumentNullException.ThrowIfNull(newWay);
        Id = (long)newWay.Id!;
        Name = newWay.Tags.ContainsKey("name") ? newWay.Tags["name"]!.ToString()! : string.Empty;
        foreach (var n in newWay.Nodes)
        {
            WayNodes.Add(n);
        }

    }
    public CustomWay(long id, string name, List<long> wayNodes)
    {
        Id = id;
        Name = name;
        WayNodes = wayNodes;
    }
    
    public CustomWay(OsmGeo? newWay)
    {
        if (newWay == null)
        {
            throw new ArgumentNullException(nameof(newWay));
        }
        else if (newWay is Way way)
        {
            Id = (long)newWay.Id!;
            foreach (var node in way.Nodes)
            {
                WayNodes.Add(node);
            }
        }
        else
        {
            throw new ArgumentException(nameof(newWay));
        }
    }
    
    
}
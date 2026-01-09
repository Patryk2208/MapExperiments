using OsmSharp;
using OsmSharp.Streams;
using OsmSharp.Tags;

namespace RoadAnalysis.Caching;
public class CustomNode
{
    public long Id {get; set;}
    public float Lat {get; set;}
    public float Lon {get; set;}

    public CustomNode(Node? newNode)
    {
        ArgumentNullException.ThrowIfNull(newNode);
        Id = (long)newNode.Id!;
        Lat = (float)newNode.Latitude!;
        Lon = (float)newNode.Longitude!;
    }

    public CustomNode(long id, float lat, float lon)
    {
        Id = id;
        Lat = lat;
        Lon = lon;
    }
    public CustomNode(OsmGeo? newNode)
    {
        if (newNode == null)
        {
            throw new ArgumentNullException(nameof(newNode));
        }
        else if (newNode is Node node)
        {
            Id = (long)node.Id!;
            Lat = (float)node.Latitude!;
            Lon = (float)node.Longitude!;
        }
        else
        {
            throw new ArgumentException(nameof(newNode));
        }
    }

    public override string ToString()
    {
        return $"{Id} at {Lat}, {Lon}";
    }
}
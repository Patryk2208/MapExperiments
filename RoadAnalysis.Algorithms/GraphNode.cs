namespace RoadAnalysis.Algorithms;

public class GraphNode
{
    public int[] Neighbors { get; set; }
    public float[] TurnRadii { get; set; }
    public float[] TurnLengths { get; set; }
}
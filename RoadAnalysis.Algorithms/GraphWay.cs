namespace RoadAnalysis.Algorithms;

public class GraphWay
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Start { get; set; }
    public int End { get; set; }
    public float Length { get; set; }
    public float Curvature { get; set; }
}
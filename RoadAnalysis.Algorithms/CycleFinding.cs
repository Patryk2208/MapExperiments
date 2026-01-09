using System.Runtime.InteropServices.JavaScript;
using ASD.Graphs;

namespace RoadAnalysis.Algorithms;

public class CycleFinding
{
    public Graph<float> Graph;
    
    public IEnumerable<List<NodeState>> FindPerfectCycle(int s, float x, float y)
    {
        var stack = new Stack<NodeState>();
        stack.Push(new NodeState(){node = s, distance = 0, prev = null});
        bool initialStep = true;
        int popCounter = 0;
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            ++popCounter;
            if (current.node == s)
            {
                if (current.distance >= x && current.distance <= y)
                {
                    //todo success
                    yield return current.ExtractPath();
                }
                if ((current.distance < x || current.distance > y) && !initialStep)
                {
                    continue;
                }
                initialStep = false;
            }
            else if (current.AlreadyVisited())
            {
                continue;
            }
            if (current.distance > y)
            {
                continue;
            }

            foreach (var neigh in Graph.OutNeighbors(current.node))
            {
                stack.Push(new NodeState() { node = neigh, distance = current.distance + Graph.GetEdgeWeight(current.node, neigh), prev = current });
            }
        }

        Console.WriteLine(popCounter);
    }

    public class NodeState
    {
        public int node;
        public float distance;
        public NodeState? prev;

        public bool AlreadyVisited()
        {
            var current = prev;
            while (current != null)
            {
                if(current.node == node)
                    return true;
                current = current.prev;
            }
            return false;
        }

        public List<NodeState> ExtractPath()
        {
            List<NodeState> res = new();
            var current = prev;
            while (current != null)
            {
                res.Add(current);
                current = current.prev;
            }
            res.Reverse();
            return res;
        }
    }
}
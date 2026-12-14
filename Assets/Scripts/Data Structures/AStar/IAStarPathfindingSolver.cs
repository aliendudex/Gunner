namespace ED262C
{
    public interface IAStarPathfindingSolver<T>
    {
        ISimpleList<GraphNode<T>> GetShortestPath(
            GraphNode<T> origin,
            GraphNode<T> destination,
            IGraph<GraphNode<T>> graph);
    }
}
using System;

namespace ED262C
{
    public class AStarSolver<T> : IAStarPathfindingSolver<T>
    {
        private readonly Func<GraphNode<T>, GraphNode<T>, int> heuristic;

        public AStarSolver(Func<GraphNode<T>, GraphNode<T>, int> heuristic)
        {
            this.heuristic = heuristic;
        }

        public ISimpleList<GraphNode<T>> GetShortestPath(GraphNode<T> origin, GraphNode<T> destination, IGraph<GraphNode<T>> graph)
        {
            // Esto guarda el costo acumulado g y el nodo anterior para cada nodo.
            ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> table = new SimpleArrayDictionary<GraphNode<T>, Edge<GraphNode<T>>>();

            // En este set se ponen nodos que todavia no fueron explorados, ordenados por su valor de f
            SimpleArrayPriorityQueue<GraphNode<T>> openSet = new SimpleArrayPriorityQueue<GraphNode<T>>();

            // En este set van los nodos que ya se exploraron.
            SimpleArraySet<GraphNode<T>> closedSet = new SimpleArraySet<GraphNode<T>>();

            // Aca se inicializa cada nodo graph con un costo infinito.
            GraphNode<T>[] vertices = graph.Vertices;

            for (int i = 0; i < vertices.Length; i++)
            {
                table.Add(vertices[i], new Edge<GraphNode<T>>(null, int.MaxValue));
            }

            // El costo de llegar al origen desde si mismo es cero.
            table[origin].weight = 0;

            // f(origin) = g(origin) + h(origin).
            openSet.Enqueue(origin, heuristic(origin, destination));

            while (!openSet.IsEmpty)
            {
                // Aca consigue el nodo con el valor f mas bajo.
                GraphNode<T> current = openSet.Dequeue();

                // Si llegamos al destino, reconstruir y devolver el camino.
                if (current == destination)
                    return GeneratePath(destination, table);

                // Aca ignora nodos que ya se exploraron.
                if (closedSet.Contains(current))
                    continue;

                // Esto explora todos los nodos vecinos de un nodo.
                ISimpleList<Edge<GraphNode<T>>> neighbors = graph.GetNeighbors(current);

                for (int i = 0; i < neighbors.Count; i++)
                {
                    GraphNode<T> neighbor = neighbors[i].to;

                    if (closedSet.Contains(neighbor))
                        continue;

                    // Esto calcula el costo de llegar a este vecino.
                    int tentativeG = table[current].weight + neighbors[i].weight;

                    // Solo se ctualiza si se encontro un mejor camino.
                    if (tentativeG < table[neighbor].weight)
                    {
                        table[neighbor].weight = tentativeG;
                        table[neighbor].to = current;

                        // f = g + h
                        int f = tentativeG + heuristic(neighbor, destination);

                        openSet.Enqueue(neighbor, f);
                    }
                }
                // Aca marca el nodo corriente como explorado.
                closedSet.Add(current);
            }

            // Return null si no se encontro ningun camino.
            return null;

        }

        private ISimpleList<GraphNode<T>> GeneratePath(GraphNode<T> destination, ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> table)
        {
            ISimpleStack<GraphNode<T>> reversePath = new SimpleLinkedStack<GraphNode<T>>();

            GraphNode<T> current = destination;

            // Esto hace que se siga a los nodos anteriores al revez.
            while (current != null)
            {
                reversePath.Push(current);
                current = table[current].to;
            }

            // Aca reversa el camino a su orden correcto.
            ISimpleList<GraphNode<T>> path = new SimpleArrayList<GraphNode<T>>(reversePath.Count);

            while (!reversePath.IsEmpty)
                path.Add(reversePath.Pop());

            return path;
        }

    }
}

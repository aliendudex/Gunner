using ED262C;
using UnityEngine;

public class Astar<T> : DijkstraSolver<T>
{
    public int g;
    public int n;
    public int f;
    public ISimpleList<GraphNode<T>> GetShortestPath(GraphNode<T> origin, GraphNode<T> destination, IGraph<GraphNode<T>> graph, ISimpleList<GraphNode<Vector2Int>> nodes)
    {
        // Creamos la "tabla" con toda la info
        ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> table = new SimpleArrayDictionary<GraphNode<T>, Edge<GraphNode<T>>>();

        SimpleArrayPriorityQueue<GraphNode<T>> unvisited = new SimpleArrayPriorityQueue<GraphNode<T>>();
        SimpleArraySet<GraphNode<T>> visited = new SimpleArraySet<GraphNode<T>>();

        // Inicializamos la tabla
        GraphNode<T>[] vertices = graph.Vertices;
        ISimpleList< Edge <GraphNode<Vector2Int>>>noded = new SimpleArrayList<Edge<GraphNode<Vector2Int>>>();

        for (int i = 0; i < vertices.Length; i++)
        {
            table.Add(vertices[i], new Edge<GraphNode<T>>(null, int.MaxValue));
            noded[i].node = nodes[i].Value;
        }

        origin.Value = noded[origin.GetHashCode()].node;
        destination.Value = noded[destination.GetHashCode()].node;

        table[origin].weight = 0;

        unvisited.Enqueue(origin, table[origin].weight + Heuristic(origin.Value, destination.Value));

        // Mientras haya algun nodo para visitar, seguimos iterando
        while (!unvisited.IsEmpty)
        {
            // Sacamos el primer nodo de la queue
            GraphNode<T> current = unvisited.Dequeue();

            if (current == destination)
            {
                break;
            }
            // Si ya lo visitamos, sigue de largo
            if (visited.Contains(current))
            {
                continue;
            }
            // Guardamos todos los vecinos del nodo a evaluar
            ISimpleList<Edge<GraphNode<T>>> neighbors = graph.GetNeighbors(current);

            // Recorremos toda la lista de vecinos
            for (int i = 0; i < neighbors.Count; i++)
            {
                // Sumamos el costo total hasta el nodo actual (de la tabla)
                // mas el costo de ese nodo actual hasta el vecino que estamos revisitando
                //GraphNode<Vector2Int> totalpower = noded;
                table[current].node = noded[current.GetHashCode()].node;
                neighbors[i].node = noded[i].node;
                table[neighbors[i].to].node = noded[neighbors[i].to.GetHashCode()].node;


                int totalWeight = table[current].weight + neighbors[i].weight;

                //int ned = Heuristic(table[current].node, neighbors[i].node);

                //int fuel = totalWeight + ned;

                // Si el costo total es menor al que esta en la tabla para el vecino
                // actualizamos ese costo con el que calculamos (buscamos siempre el menor costo)
                if (totalWeight < table[neighbors[i].to].weight)
                {
                    table[neighbors[i].to].weight = totalWeight;
                    table[neighbors[i].to].to = current;
                }

                // Agregamos el vecino a la queue si no fue ya visitado
                if (!visited.Contains(neighbors[i].to))
                {
                    unvisited.Enqueue(neighbors[i].to, totalWeight + Heuristic(neighbors[i].to.Value, destination.Value));
                }
            }

            visited.Add(current);
        }
        // Si el ultimo no es alcanzable, no hay camino posible y devolvemos null
        if (table[destination].to == null) return null;
        return GeneratePath(destination, table);
    }

    public int Heuristic(Vector2Int origin, Vector2Int destination)
    {
        return (origin.x - destination.x) + (origin.y - destination.y);
    }

}

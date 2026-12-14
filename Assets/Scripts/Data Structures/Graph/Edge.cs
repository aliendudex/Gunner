using UnityEngine;

namespace ED262C
{
    public class Edge<T>
    {
        public T to;
        public int weight;
        public int fuel;
        public Vector2Int node;

        public Edge(T to, int weight)
        {
            this.to = to;
            this.weight = weight;
        }

        public Edge(Vector2Int node) 
        { 
            this.node = node; 
        }

        // Compara dos Edges para saber si son iguales
        public override bool Equals(object obj)
        {
            if (obj.GetType() != GetType())
            {
                return false;
            }
            Edge<T> other = (Edge<T>)obj;

            if (other.to == null || !other.to.Equals(to))
            {
                return false;
            }

            if (other.weight != weight)
            {
                return false;
            }
            return true;
        }
    }
}

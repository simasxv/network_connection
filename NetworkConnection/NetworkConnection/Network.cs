namespace NetworkConnection
{
    public class Network
    {
        private readonly Dictionary<int, HashSet<int>> _adjacencyList;
        private readonly int _size;

        public Network(int size)
        {
            if (size <= 0)
                throw new ArgumentException("Tamanho deve ser positivo");

            _size = size;
            _adjacencyList = new Dictionary<int, HashSet<int>>();

            for (int i = 1; i <= size; i++)
            {
                _adjacencyList[i] = new HashSet<int>();
            }
        }

        private void Validate(int a, int b)
        {
            if (a < 1 || a > _size || b < 1 || b > _size)
                throw new ArgumentException("Index do nó inválido.");
            if (a == b)
                throw new ArgumentException("Não é possível conectar um nó em si mesmo.");
        }

        public void Connect(int a, int b)
        {
            Validate(a, b);

            _adjacencyList[a].Add(b);
            _adjacencyList[b].Add(a);

        }

        public void Disconnect(int a, int b)
        {
            Validate(a, b);

            if (!_adjacencyList[a].Contains(b))
                throw new ArgumentException("Nós não estão conectados.");

            _adjacencyList[a].Remove(b);
            _adjacencyList[b].Remove(a);
        }

        public bool Query(int a, int b)
        {
            return LevelConnection(a, b) > 0;
        }

        public int LevelConnection(int start, int end)
        {
            Validate(start, end);

            var visited = new HashSet<int>();
            var queue = new Queue<(int node, int level)>();

            queue.Enqueue((start, 0));
            visited.Add(start);

            while (queue.Count > 0)
            {
                var (current, level) = queue.Dequeue();
                if (current == end)
                    return level;
                foreach (var neighbor in _adjacencyList[current])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue((neighbor, level + 1));
                    }
                }
            }
            return -1;
        }

    }
}

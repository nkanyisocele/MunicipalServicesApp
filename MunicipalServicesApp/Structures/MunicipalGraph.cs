using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.Structures
{
    public class MunicipalGraph
    {
        private Dictionary<string, List<string>> adjacencyList = new Dictionary<string, List<string>>();

        public void AddZone(string zone)
        {
            if (!adjacencyList.ContainsKey(zone))
            {
                adjacencyList[zone] = new List<string>();
            }
        }

        public void AddConnection(string zone1, string zone2)
        {
            AddZone(zone1);
            AddZone(zone2);
            if (!adjacencyList[zone1].Contains(zone2)) adjacencyList[zone1].Add(zone2);
            if (!adjacencyList[zone2].Contains(zone1)) adjacencyList[zone2].Add(zone1); // Undirected
        }

        public List<string> GetNeighbors(string zone)
        {
            if (adjacencyList.ContainsKey(zone)) return adjacencyList[zone];
            return new List<string>();
        }

        // BFS Traversal to trace area dependencies or localized service outages
        public List<string> GetImpactZoneBFS(string startZone)
        {
            List<string> visited = new List<string>();
            Queue<string> queue = new Queue<string>();

            if (!adjacencyList.ContainsKey(startZone)) return visited;

            queue.Enqueue(startZone);
            visited.Add(startZone);

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                foreach (string neighbor in adjacencyList[current])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return visited;
        }
    }
}


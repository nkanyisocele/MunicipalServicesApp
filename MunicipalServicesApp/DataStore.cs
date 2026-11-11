using System;
using System.Collections.Generic;
using MunicipalServicesApp.Structures;

namespace MunicipalServicesApp
{
    public static class DataStore
    {
        // Global instances accessible from any form
        public static ServiceRequestTree RequestTree = new ServiceRequestTree();
        public static PriorityHeap RequestHeap = new PriorityHeap();
        public static MunicipalGraph ZoneGraph = new MunicipalGraph();

        // Standard lookup collection for tracking raw lists if needed
        public static List<RequestNode> AllRequests = new List<RequestNode>();

        static DataStore()
        {
            InitializeGraph();
            InitializeSampleRequests();
        }

        private static void InitializeGraph()
        {
            // Map adjacent South African municipal zones/wards
            ZoneGraph.AddConnection("Ward 1 (Central)", "Ward 2 (North)");
            ZoneGraph.AddConnection("Ward 1 (Central)", "Ward 3 (East)");
            ZoneGraph.AddConnection("Ward 2 (North)", "Ward 4 (Industrial)");
            ZoneGraph.AddConnection("Ward 3 (East)", "Ward 5 (South)");
            ZoneGraph.AddConnection("Ward 4 (Industrial)", "Ward 5 (South)");
        }

        private static void InitializeSampleRequests()
        {
            // Create a diverse sample tracking set
            var items = new List<RequestNode>
            {
                new RequestNode(1004, "Burst main pipe causing street flooding.", "Water & Sanitation", "In Progress", "Ward 1 (Central)", 10), // Critical Priority
                new RequestNode(1001, "Pothole on Main Road causing traffic risks.", "Roads & Stormwater", "Pending", "Ward 2 (North)", 4),
                new RequestNode(1005, "Faulty electrical substation transformer.", "Electricity", "Assigned", "Ward 4 (Industrial)", 9),     // High Priority
                new RequestNode(1002, "Illegal waste dumping in public park grounds.", "Waste Management", "Resolved", "Ward 3 (East)", 2),
                new RequestNode(1003, "Damaged street lighting pole near school.", "Electricity", "Pending", "Ward 1 (Central)", 5)
            };

            // Populate both the search index (Tree) and the urgency priority list (Heap)
            foreach (var node in items)
            {
                RequestTree.Insert(node.RequestId, node.Description, node.Category, node.Status, node.Zone, node.Priority);
                RequestHeap.Insert(node);
                AllRequests.Add(node);
            }
        }
    }
}


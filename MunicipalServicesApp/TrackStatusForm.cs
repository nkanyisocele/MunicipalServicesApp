using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MunicipalServicesApp.Structures;

namespace MunicipalServicesApp
{
    public partial class TrackStatusForm : Form
    {
        public TrackStatusForm()
        {
            InitializeComponent();
        }

        private void TrackStatusForm_Load(object sender, EventArgs e)
        {
            // Set up our GridView columns programmatically
            dgvRequests.ColumnCount = 5;
            dgvRequests.Columns[0].Name = "ID";
            dgvRequests.Columns[1].Name = "Category";
            dgvRequests.Columns[2].Name = "Description";
            dgvRequests.Columns[3].Name = "Status";
            dgvRequests.Columns[4].Name = "Priority Level";

            // Automatically load data from our priority heap on startup
            LoadPriorityQueueData();

            // Populating the Graph search selection combo-box
            cmbZones.Items.AddRange(new string[] {
                "Ward 1 (Central)",
                "Ward 2 (North)",
                "Ward 3 (East)",
                "Ward 4 (Industrial)",
                "Ward 5 (South)"
            });
            if (cmbZones.Items.Count > 0) cmbZones.SelectedIndex = 0;
        }

        // Tier 1: Max-Heap / Priority Queue implementation display
        private void LoadPriorityQueueData()
        {
            dgvRequests.Rows.Clear();
            List<RequestNode> prioritizedList = DataStore.RequestHeap.GetAllSortedRequests();

            foreach (var req in prioritizedList)
            {
                dgvRequests.Rows.Add(req.RequestId, req.Category, req.Description, req.Status, req.Priority);
            }
        }

        // Tier 2: Binary Search Tree (BST) Logarithmic O(log n) Exact Matching Lookups
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSearchId.Text, out int searchId))
            {
                RequestNode result = DataStore.RequestTree.Search(searchId);

                if (result != null)
                {
                    MessageBox.Show($"Ticket Found via BST Lookup Index:\n\n" +
                                    $"ID: {result.RequestId}\n" +
                                    $"Category: {result.Category}\n" +
                                    $"Status: {result.Status}\n" +
                                    $"Zone: {result.Zone}\n" +
                                    $"Description: {result.Description}",
                                    "System Search Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No active service request matches that specific ID within the balanced system index.",
                                    "Ticket Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please type in a valid numeric Ticket ID identifier to query the index.",
                                "Invalid Entry", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tier 3: Adjacency List Network Graph Area Interdependency Analysis
        private void btnTraceImpact_Click(object sender, EventArgs e)
        {
            if (cmbZones.SelectedItem != null)
            {
                string targetZone = cmbZones.SelectedItem.ToString();
                List<string> impactedAreas = DataStore.ZoneGraph.GetImpactZoneBFS(targetZone);

                lstImpactedZones.Items.Clear();
                foreach (string area in impactedAreas)
                {
                    lstImpactedZones.Items.Add(area);
                }
            }
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close(); // Safely clean-up thread visibility tracking state frame
        }
    }
}


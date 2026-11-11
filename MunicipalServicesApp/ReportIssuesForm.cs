using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class ReportIssuesForm : Form
    {
        // Internal structure to hold our issue data cleanly
        private struct LocalIssue
        {
            public string IssueID;
            public string Location;
            public string Category;
            public string Description;
            public string FilePath;
            public string Status;
        }

        // Rubric Requirement: Use of appropriate data structures (List)
        private List<LocalIssue> SavedIssuesList = new List<LocalIssue>();
        private string attachedFilePath = "";

        public ReportIssuesForm(EventRegistry sharedRegistry)
        {
            InitializeComponent();
            SetupDropdownItems();
            ConfigureDashboardColumns();
        }

        // Fills the dropdown box with standard municipal options
        private void SetupDropdownItems()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Water & Sanitation");
            cmbCategory.Items.Add("Electricity / Power Outage");
            cmbCategory.Items.Add("Roads & Potholes");
            cmbCategory.Items.Add("Refuse Removal");
            cmbCategory.SelectedIndex = 0; // Default selection
        }

        // Configures the reporting status tracking pane visually
        private void ConfigureDashboardColumns()
        {
            lstvRequests.View = View.Details;
            lstvRequests.FullRowSelect = true;
            lstvRequests.GridLines = true;

            lstvRequests.Columns.Clear();
            lstvRequests.Columns.Add("Issue ID", 80);
            lstvRequests.Columns.Add("Category", 140);
            lstvRequests.Columns.Add("Location", 140);
            lstvRequests.Columns.Add("Status Tracking", 110);
        }

        // Code for the Media Attachment button
        private void btnBrowseMedia_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Filter = "Images (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|All Files (*.*)|*.*";
                fileDialog.Title = "Select an Issue Attachment";

                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    attachedFilePath = fileDialog.FileName;
                    lblFilePath.Text = Path.GetFileName(attachedFilePath);
                }
            }
        }

        // Code for the Submit button
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Simple validation check
            if (string.IsNullOrWhiteSpace(txtLocation.Text) || string.IsNullOrWhiteSpace(rtxtDescription.Text))
            {
                MessageBox.Show("Please fill out both the location and description fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Save form values into our collection structure
            LocalIssue newIssue = new LocalIssue
            {
                IssueID = "MUN-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper(),
                Location = txtLocation.Text.Trim(),
                Category = cmbCategory.SelectedItem?.ToString() ?? "Water & Sanitation",
                Description = rtxtDescription.Text.Trim(),
                FilePath = attachedFilePath,
                Status = "Logged" // Default starting step for progress tracking
            };        

            SavedIssuesList.Add(newIssue);

            // Push new issue into Part 3 DataStore (BST, Max-Heap, and Global List)
            int newId = 1001 + DataStore.AllRequests.Count;
            int priority = cmbCategory.SelectedItem?.ToString() == "Water & Sanitation" ? 8 : 5;
            string zone = string.IsNullOrWhiteSpace(txtLocation.Text) ? "Ward 1 (Central)" : txtLocation.Text.Trim();

            var newRequest = new MunicipalServicesApp.Structures.RequestNode(
                newId,
                rtxtDescription.Text.Trim(),
                cmbCategory.SelectedItem?.ToString() ?? "Water & Sanitation",
                "Logged",
                zone,
                priority
            );

            DataStore.RequestTree.Insert(newRequest.RequestId, newRequest.Description, newRequest.Category, newRequest.Status, newRequest.Zone, newRequest.Priority);
            DataStore.RequestHeap.Insert(newRequest);
            DataStore.AllRequests.Add(newRequest);

            // Instantly update the visual dashboard
            UpdateDashboardUI();

            // Notify user of success
            MessageBox.Show($"Success! Your issue has been logged under reference: {newIssue.IssueID}", "Logged Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset the fields for the next entry
            ClearFormInputs();

  
        }

        // Refreshes the display box with the contents of our data structure list
        private void UpdateDashboardUI()
        {
            lstvRequests.Items.Clear();

            foreach (var issue in SavedIssuesList)
            {
                ListViewItem rowItem = new ListViewItem(issue.IssueID);
                rowItem.SubItems.Add(issue.Category);
                rowItem.SubItems.Add(issue.Location);
                rowItem.SubItems.Add(issue.Status);

                lstvRequests.Items.Add(rowItem);
            }
        }

        private void ClearFormInputs()
        {
            txtLocation.Clear();
            rtxtDescription.Clear();
            cmbCategory.SelectedIndex = 0;
            attachedFilePath = "";
            lblFilePath.Text = "No file chosen";
        }

        // Close this window and go back to the Main Menu
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReportIssuesForm_Load(object sender, EventArgs e)
        {

        }
    }
}



using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class ReportIssuesForm : Form
    {
        // Simple internal structure to hold issue data locally
        private struct LocalIssue
        {
            public string Location;
            public string Category;
            public string Description;
            public string FilePath;
        }

        // Data structure to hold all logged issues
        private List<LocalIssue> SavedIssuesList = new List<LocalIssue>();
        private string attachedFilePath = "";

        public ReportIssuesForm()
        {
            InitializeComponent();
            SetupDropdownItems();
        }

        // Fills the dropdown box with standard municipal options
        private void SetupDropdownItems()
        {
            cmbCategory.Items.Add("Water & Sanitation");
            cmbCategory.Items.Add("Electricity / Power Outage");
            cmbCategory.Items.Add("Roads & Potholes");
            cmbCategory.Items.Add("Refuse Removal");
            cmbCategory.SelectedIndex = 0; // Default selection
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
            LocalIssue newIssue;
            newIssue.Location = txtLocation.Text.Trim();
            newIssue.Category = cmbCategory.SelectedItem.ToString();
            newIssue.Description = rtxtDescription.Text.Trim();
            newIssue.FilePath = attachedFilePath;

            SavedIssuesList.Add(newIssue);

            // Notify user of success
            MessageBox.Show("Thank you! Your issue has been successfully logged.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset the fields for the next entry
            ClearFormInputs();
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
    }
}


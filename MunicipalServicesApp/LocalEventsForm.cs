using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MunicipalServicesApp
{

    public partial class LocalEventsForm : Form
    {
        // Reference instance to our backend registry system
        private EventRegistry registry;

        // Line 12: Change dgvEvents to LocalEventsForm
        public LocalEventsForm(EventRegistry sharedRegistry)
        {
            InitializeComponent();
            this.registry = sharedRegistry;


            // Set up form window configurations
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Local Events & Announcements";
        }

        private void LocalEventsForm_Load(object sender, EventArgs e)
        {
            ConfigureDataDisplays();
            PopulateCategoryFilter();
            DisplayUrgentQueue();
            RefreshEventGrid(registry.SearchEvents(null, null)); // Initial load of all events
            UpdateSmartRecommendations();
        }

        private void ConfigureDataDisplays()
        {
            // Configure DataGridView columns for a clean aesthetic layout
            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "ID";
            dataGridView1.Columns[1].Name = "Event Title";
            dataGridView1.Columns[2].Name = "Category";
            dataGridView1.Columns[3].Name = "Date";
            dataGridView1.Columns[4].Name = "Location";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // Fulfills Set requirement: dynamically populate unique categories into search dropdown
        private void PopulateCategoryFilter()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");

            foreach (var category in registry.UniqueCategories)
            {
                cmbCategory.Items.Add(category);
            }
            cmbCategory.SelectedIndex = 0;
        }

        // Fulfills Queue requirement: display flash notices to user first
        private void DisplayUrgentQueue()
        {
            lstAnnouncements.Items.Clear();
            // Clone/iterate the active announcement pipeline
            foreach (var notice in registry.AnnouncementQueue)
            {
                lstAnnouncements.Items.Add($"[{notice.Category}] {notice.Title} - {notice.Location}");
            }
        }

        // Fulfills Dictionary requirement: populating sorted rows into the visual UI
        private void RefreshEventGrid(List<LocalEvent> events)
        {
            dataGridView1.Rows.Clear();
            foreach (var ev in events)
            {
                dataGridView1.Rows.Add(ev.EventId, ev.Title, ev.Category, ev.EventDate.ToShortDateString(), ev.Location);
            }
        }

        // Fulfills Smart Recommendation metric: dynamically renders suggested options
        private void UpdateSmartRecommendations()
        {
            lstRecommendations.Items.Clear();
            var recommendations = registry.GetSmartRecommendations();

            foreach (var rec in recommendations)
            {
                lstRecommendations.Items.Add($"{rec.Title} ({rec.Category}) - {rec.EventDate.ToShortDateString()}");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Safely extract selected category string or leave null if "All Categories" is picked
            string? selectedCategory = cmbCategory.SelectedIndex > 0 ? cmbCategory.SelectedItem?.ToString() : null;
            DateTime? selectedDate = dtpEventDate.Checked ? (DateTime?)dtpEventDate.Value.Date : null;

            // Execute search tracking engine
            var filteredResults = registry.SearchEvents(selectedCategory, selectedDate);

            // Re-render visual UI layouts
            RefreshEventGrid(filteredResults);
            UpdateSmartRecommendations();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cmbCategory.SelectedIndex = 0;
            dtpEventDate.Value = DateTime.Today;
            RefreshEventGrid(registry.SearchEvents(null, null));
        }


        // Clean navigation hook back to parent landing zone
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LocalEventsForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

     
    }
}


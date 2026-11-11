using System;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class Form1 : Form
    {
        // Fulfills Core Data Requirement: Instantiate a unified registry context 
        // that handles our Stacks, Queues, Sets, and SortedDictionaries.
        private EventRegistry sharedRegistry;

        public Form1()
        {
            InitializeComponent();
            sharedRegistry = new EventRegistry(); // Instantiated once on launch
        }

        // Navigation engine to launch the local events sub-system window interface
        private void btnLocalEvents_Click(object sender, EventArgs e)
        {
            // Pass the active data profile reference through the window constructor
            LocalEventsForm eventsPage = new LocalEventsForm(sharedRegistry);

            this.Hide();             // Hide main portal layout smoothly
            eventsPage.ShowDialog(); // Open the new events system as a modal screen
            this.Show();             // Restore main portal view when sub-window closes
        }

        // Optional standard button hooks from Part 1 requirements
        private void btnReportIssue_Click(object sender, EventArgs e)
        {
            // Pass the active data profile reference through the window constructor
            ReportIssuesForm reportPage = new ReportIssuesForm(sharedRegistry);

            this.Hide();             // Hide main portal layout smoothly
            reportPage.ShowDialog(); // Open the new events system as a modal screen
            this.Show();             // Restore main portal view when sub-window closes

        }

        private void btnCheckService_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (TrackStatusForm statusForm = new TrackStatusForm())
            {
                statusForm.ShowDialog();
            }

            this.Show();

        }
    }
}


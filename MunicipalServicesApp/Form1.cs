using System;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Opens the working core module we just built
        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            ReportIssuesForm reportWindow = new ReportIssuesForm();
            reportWindow.ShowDialog(); // ShowDialog prevents clicking the main menu while open
        }

        // Opens the upcoming Local Events placeholder module
        private void btnLocalEvents_Click(object sender, EventArgs e)
        {
            LocalEventsForm eventsWindow = new LocalEventsForm();
            eventsWindow.ShowDialog();
        }

        // Opens the upcoming Service Status tracker module
        private void btnServiceStatus_Click(object sender, EventArgs e)
        {
            ServiceStatusForm statusWindow = new ServiceStatusForm();
            statusWindow.ShowDialog();
        }
    }
}

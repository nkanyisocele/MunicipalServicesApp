namespace MunicipalServicesApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            // Create an instance of your new reporting window
            ReportIssuesForm reportingWindow = new ReportIssuesForm();

            // Display the reporting window to the user
            reportingWindow.Show();
        }

    }
}

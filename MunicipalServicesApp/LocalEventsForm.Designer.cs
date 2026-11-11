namespace MunicipalServicesApp
{
    partial class LocalEventsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAnnouncements = new Label();
            cmbCategory = new ComboBox();
            dtpEventDate = new DateTimePicker();
            btnSearch = new Button();
            btnClearFilters = new Button();
            lstRecommendations = new ListBox();
            lstAnnouncements = new ListBox();
            dataGridView1 = new DataGridView();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblAnnouncements
            // 
            lblAnnouncements.AutoSize = true;
            lblAnnouncements.Location = new Point(26, 16);
            lblAnnouncements.Name = "lblAnnouncements";
            lblAnnouncements.Size = new Size(176, 15);
            lblAnnouncements.TabIndex = 0;
            lblAnnouncements.Text = "⚠️ Urgent Bulletins (Live Queue)";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(31, 146);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(201, 23);
            cmbCategory.TabIndex = 2;
            // 
            // dtpEventDate
            // 
            dtpEventDate.Location = new Point(30, 175);
            dtpEventDate.Name = "dtpEventDate";
            dtpEventDate.Size = new Size(200, 23);
            dtpEventDate.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(245, 41);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(109, 42);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search Events";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Location = new Point(247, 92);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(107, 44);
            btnClearFilters.TabIndex = 5;
            btnClearFilters.Text = "Clear Filters";
            btnClearFilters.UseVisualStyleBackColor = true;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // lstRecommendations
            // 
            lstRecommendations.FormattingEnabled = true;
            lstRecommendations.ItemHeight = 15;
            lstRecommendations.Location = new Point(30, 204);
            lstRecommendations.Name = "lstRecommendations";
            lstRecommendations.Size = new Size(202, 94);
            lstRecommendations.TabIndex = 7;
            //lstRecommendations.SelectedIndexChanged += lstRecommendations_SelectedIndexChanged;
            // 
            // lstAnnouncements
            // 
            lstAnnouncements.FormattingEnabled = true;
            lstAnnouncements.ItemHeight = 15;
            lstAnnouncements.Location = new Point(30, 42);
            lstAnnouncements.Name = "lstAnnouncements";
            lstAnnouncements.Size = new Size(202, 94);
            lstAnnouncements.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(360, 42);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(285, 152);
            dataGridView1.TabIndex = 8;
            //dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(247, 146);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(107, 47);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back to Main Menu\n";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // LocalEventsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(dataGridView1);
            Controls.Add(lstRecommendations);
            Controls.Add(btnClearFilters);
            Controls.Add(btnSearch);
            Controls.Add(dtpEventDate);
            Controls.Add(cmbCategory);
            Controls.Add(lstAnnouncements);
            Controls.Add(lblAnnouncements);
            Name = "LocalEventsForm";
            Text = "LocalEventsForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAnnouncements;
        private ComboBox cmbCategory;
        private DateTimePicker dtpEventDate;
        private Button btnSearch;
        private Button btnClearFilters;
        private ListBox lstRecommendations;
        private ListBox lstAnnouncements;
        private DataGridView dataGridView1;
        private Button btnBack;
    }
}
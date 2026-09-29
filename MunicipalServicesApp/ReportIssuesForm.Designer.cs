namespace MunicipalServicesApp
{
    partial class ReportIssuesForm
    {
      
        private System.ComponentModel.IContainer components = null;

       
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


        private void InitializeComponent()
        {
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblDescription = new Label();
            rtxtDescription = new RichTextBox();
            btnBrowseMedia = new Button();
            lblFilePath = new Label();
            btnSubmit = new Button();
            btnBack = new Button();
            lstvRequests = new ListView();
            SuspendLayout();
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(12, 39);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(109, 15);
            lblLocation.TabIndex = 0;
            lblLocation.Text = "Location / Address:";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(124, 31);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(228, 23);
            txtLocation.TabIndex = 1;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(12, 80);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(58, 15);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(124, 72);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(228, 23);
            cmbCategory.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 126);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(73, 15);
            lblDescription.TabIndex = 4;
            lblDescription.Text = " Description:";
            // 
            // rtxtDescription
            // 
            rtxtDescription.Location = new Point(124, 126);
            rtxtDescription.Name = "rtxtDescription";
            rtxtDescription.Size = new Size(475, 96);
            rtxtDescription.TabIndex = 5;
            rtxtDescription.Text = "";
            // 
            // btnBrowseMedia
            // 
            btnBrowseMedia.Location = new Point(124, 237);
            btnBrowseMedia.Name = "btnBrowseMedia";
            btnBrowseMedia.Size = new Size(228, 23);
            btnBrowseMedia.TabIndex = 6;
            btnBrowseMedia.Text = "Attach Image / Document";
            btnBrowseMedia.UseVisualStyleBackColor = true;
            btnBrowseMedia.Click += btnBrowseMedia_Click;
            // 
            // lblFilePath
            // 
            lblFilePath.AutoSize = true;
            lblFilePath.Location = new Point(12, 245);
            lblFilePath.Name = "lblFilePath";
            lblFilePath.Size = new Size(86, 15);
            lblFilePath.TabIndex = 7;
            lblFilePath.Text = " No file chosen";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(124, 288);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(90, 23);
            btnSubmit.TabIndex = 8;
            btnSubmit.Text = "Submit Issue";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(220, 288);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(132, 23);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back to Main Menu";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lstvRequests
            // 
            lstvRequests.Location = new Point(375, 237);
            lstvRequests.Name = "lstvRequests";
            lstvRequests.Size = new Size(224, 97);
            lstvRequests.TabIndex = 10;
            lstvRequests.UseCompatibleStateImageBehavior = false;
            // 
            // ReportIssuesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(lstvRequests);
            Controls.Add(btnBack);
            Controls.Add(btnSubmit);
            Controls.Add(lblFilePath);
            Controls.Add(btnBrowseMedia);
            Controls.Add(rtxtDescription);
            Controls.Add(lblDescription);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtLocation);
            Controls.Add(lblLocation);
            Name = "ReportIssuesForm";
            Text = "Municipal Services - Report an Issue";
            Load += ReportIssuesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblDescription;
        private RichTextBox rtxtDescription;
        private Button btnBrowseMedia;
        private Label lblFilePath;
        private Button btnSubmit;
        private Button btnBack;
        private ListView lstvRequests;
    }
}
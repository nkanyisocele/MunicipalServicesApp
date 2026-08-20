namespace MunicipalServicesApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnReportIssues = new Button();
            btnLocalEvents = new Button();
            btnServiceStatus = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 16F);
            lblTitle.Location = new Point(276, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(257, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Municipal Services Portal";
            // 
            // btnReportIssues
            // 
            btnReportIssues.Location = new Point(12, 64);
            btnReportIssues.Name = "btnReportIssues";
            btnReportIssues.Size = new Size(100, 23);
            btnReportIssues.TabIndex = 1;
            btnReportIssues.Text = "Report an Issue";
            btnReportIssues.UseVisualStyleBackColor = true;
            btnReportIssues.Click += btnReportIssues_Click;
            // 
            // btnLocalEvents
            // 
            btnLocalEvents.Location = new Point(12, 93);
            btnLocalEvents.Name = "btnLocalEvents";
            btnLocalEvents.Size = new Size(222, 23);
            btnLocalEvents.TabIndex = 2;
            btnLocalEvents.Text = "Local Events And Announcements";
            btnLocalEvents.UseVisualStyleBackColor = true;
            btnLocalEvents.Click += btnLocalEvents_Click;
            // 
            // btnServiceStatus
            // 
            btnServiceStatus.Location = new Point(12, 122);
            btnServiceStatus.Name = "btnServiceStatus";
            btnServiceStatus.Size = new Size(100, 23);
            btnServiceStatus.TabIndex = 3;
            btnServiceStatus.Text = "Check Service Status";
            btnServiceStatus.UseVisualStyleBackColor = true;
            btnServiceStatus.Click += btnServiceStatus_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnServiceStatus);
            Controls.Add(btnLocalEvents);
            Controls.Add(btnReportIssues);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnReportIssues;
        private Button btnLocalEvents;
        private Button btnServiceStatus;
    }
}

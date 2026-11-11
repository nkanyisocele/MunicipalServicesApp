namespace MunicipalServicesApp
{
    partial class TrackStatusForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.txtSearchId = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.lblGraphTitle = new System.Windows.Forms.Label();
            this.cmbZones = new System.Windows.Forms.ComboBox();
            this.btnTraceImpact = new System.Windows.Forms.Button();
            this.lstImpactedZones = new System.Windows.Forms.ListBox();
            this.btnBackToMenu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSearchTitle
            // 
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearchTitle.Location = new System.Drawing.Point(20, 20);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Size = new System.Drawing.Size(262, 19);
            this.lblSearchTitle.TabIndex = 0;
            this.lblSearchTitle.Text = "Search Request (Binary Search Tree Index)";
            // 
            // txtSearchId
            // 
            this.txtSearchId.Location = new System.Drawing.Point(24, 45);
            this.txtSearchId.Name = "txtSearchId";
            this.txtSearchId.Size = new System.Drawing.Size(180, 20);
            this.txtSearchId.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(215, 43);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(130, 23);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search via BST";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.Location = new System.Drawing.Point(20, 90);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(296, 19);
            this.lblDashboardTitle.TabIndex = 3;
            this.lblDashboardTitle.Text = "Urgent Request Dashboard (Priority Max-Heap)";
            // 
            // dgvRequests
            // 
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.AllowUserToDeleteRows = false;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequests.Location = new System.Drawing.Point(24, 115);
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.Size = new System.Drawing.Size(740, 200);
            this.dgvRequests.TabIndex = 4;
            // 
            // lblGraphTitle
            // 
            this.lblGraphTitle.AutoSize = true;
            this.lblGraphTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGraphTitle.Location = new System.Drawing.Point(20, 335);
            this.lblGraphTitle.Name = "lblGraphTitle";
            this.lblGraphTitle.Size = new System.Drawing.Size(315, 19);
            this.lblGraphTitle.TabIndex = 5;
            this.lblGraphTitle.Text = "Zonal Dependency Analysis (Adjacency List Graph)";
            // 
            // cmbZones
            // 
            this.cmbZones.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbZones.FormattingEnabled = true;
            this.cmbZones.Location = new System.Drawing.Point(24, 360);
            this.cmbZones.Name = "cmbZones";
            this.cmbZones.Size = new System.Drawing.Size(200, 21);
            this.cmbZones.TabIndex = 6;
            // 
            // btnTraceImpact
            // 
            this.btnTraceImpact.Location = new System.Drawing.Point(240, 358);
            this.btnTraceImpact.Name = "btnTraceImpact";
            this.btnTraceImpact.Size = new System.Drawing.Size(150, 23);
            this.btnTraceImpact.TabIndex = 7;
            this.btnTraceImpact.Text = "Analyze Impact (BFS)";
            this.btnTraceImpact.UseVisualStyleBackColor = true;
            this.btnTraceImpact.Click += new System.EventHandler(this.btnTraceImpact_Click);
            // 
            // lstImpactedZones
            // 
            this.lstImpactedZones.FormattingEnabled = true;
            this.lstImpactedZones.Location = new System.Drawing.Point(24, 395);
            this.lstImpactedZones.Name = "lstImpactedZones";
            this.lstImpactedZones.Size = new System.Drawing.Size(366, 95);
            this.lstImpactedZones.TabIndex = 8;
            // 
            // btnBackToMenu
            // 
            this.btnBackToMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToMenu.Location = new System.Drawing.Point(614, 460);
            this.btnBackToMenu.Name = "btnBackToMenu";
            this.btnBackToMenu.Size = new System.Drawing.Size(150, 30);
            this.btnBackToMenu.TabIndex = 9;
            this.btnBackToMenu.Text = "Back to Main Menu";
            this.btnBackToMenu.UseVisualStyleBackColor = true;
            this.btnBackToMenu.Click += new System.EventHandler(this.btnBackToMenu_Click);
            // 
            // TrackStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 515);
            this.Controls.Add(this.btnBackToMenu);
            this.Controls.Add(this.lstImpactedZones);
            this.Controls.Add(this.btnTraceImpact);
            this.Controls.Add(this.cmbZones);
            this.Controls.Add(this.lblGraphTitle);
            this.Controls.Add(this.dgvRequests);
            this.Controls.Add(this.lblDashboardTitle);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearchId);
            this.Controls.Add(this.lblSearchTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "TrackStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Municipal Portal - Track Service Request Status";
            this.Load += new System.EventHandler(this.TrackStatusForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSearchTitle;
        private System.Windows.Forms.TextBox txtSearchId;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Label lblGraphTitle;
        private System.Windows.Forms.ComboBox cmbZones;
        private System.Windows.Forms.Button btnTraceImpact;
        private System.Windows.Forms.ListBox lstImpactedZones;
        private System.Windows.Forms.Button btnBackToMenu;
    }
}

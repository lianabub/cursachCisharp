namespace TravelLatte
{
    partial class ReportsForm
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

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalBookings = new System.Windows.Forms.Label();
            this.lblTotalDestinations = new System.Windows.Forms.Label();
            this.lblTotalClients = new System.Windows.Forms.Label();
            this.panelCenter = new System.Windows.Forms.Panel();
            this.dataGridViewMonthly = new System.Windows.Forms.DataGridView();
            this.lblMonthly = new System.Windows.Forms.Label();
            this.dataGridViewPopular = new System.Windows.Forms.DataGridView();
            this.lblPopular = new System.Windows.Forms.Label();
            this.dataGridViewStatus = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExportBookings = new System.Windows.Forms.Button();
            this.btnExportDestinations = new System.Windows.Forms.Button();
            this.btnExportClients = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.panelCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMonthly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPopular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStatus)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.panelTop.Size = new System.Drawing.Size(1000, 80);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(82)))), ((int)(((byte)(45)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Отчеты и статистика";
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.panelStats.Controls.Add(this.lblTotalRevenue);
            this.panelStats.Controls.Add(this.lblTotalBookings);
            this.panelStats.Controls.Add(this.lblTotalDestinations);
            this.panelStats.Controls.Add(this.lblTotalClients);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 80);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(30, 10, 30, 10);
            this.panelStats.Size = new System.Drawing.Size(1000, 60);
            this.panelStats.TabIndex = 1;
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(82)))), ((int)(((byte)(45)))));
            this.lblTotalRevenue.Location = new System.Drawing.Point(720, 20);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(92, 18);
            this.lblTotalRevenue.TabIndex = 4;
            this.lblTotalRevenue.Text = "Доход: 0 ₽";
            // 
            // lblTotalBookings
            // 
            this.lblTotalBookings.AutoSize = true;
            this.lblTotalBookings.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTotalBookings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(54)))), ((int)(((byte)(33)))));
            this.lblTotalBookings.Location = new System.Drawing.Point(480, 20);
            this.lblTotalBookings.Name = "lblTotalBookings";
            this.lblTotalBookings.Size = new System.Drawing.Size(124, 18);
            this.lblTotalBookings.TabIndex = 3;
            this.lblTotalBookings.Text = "Бронирований: 0";
            // 
            // lblTotalDestinations
            // 
            this.lblTotalDestinations.AutoSize = true;
            this.lblTotalDestinations.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTotalDestinations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(54)))), ((int)(((byte)(33)))));
            this.lblTotalDestinations.Location = new System.Drawing.Point(250, 20);
            this.lblTotalDestinations.Name = "lblTotalDestinations";
            this.lblTotalDestinations.Size = new System.Drawing.Size(116, 18);
            this.lblTotalDestinations.TabIndex = 2;
            this.lblTotalDestinations.Text = "Направлений: 0";
            // 
            // lblTotalClients
            // 
            this.lblTotalClients.AutoSize = true;
            this.lblTotalClients.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTotalClients.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(54)))), ((int)(((byte)(33)))));
            this.lblTotalClients.Location = new System.Drawing.Point(35, 20);
            this.lblTotalClients.Name = "lblTotalClients";
            this.lblTotalClients.Size = new System.Drawing.Size(91, 18);
            this.lblTotalClients.TabIndex = 1;
            this.lblTotalClients.Text = "Клиентов: 0";
            // 
            // panelCenter
            // 
            this.panelCenter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.panelCenter.Controls.Add(this.dataGridViewMonthly);
            this.panelCenter.Controls.Add(this.lblMonthly);
            this.panelCenter.Controls.Add(this.dataGridViewPopular);
            this.panelCenter.Controls.Add(this.lblPopular);
            this.panelCenter.Controls.Add(this.dataGridViewStatus);
            this.panelCenter.Controls.Add(this.lblStatus);
            this.panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCenter.Location = new System.Drawing.Point(0, 140);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Padding = new System.Windows.Forms.Padding(30, 10, 30, 10);
            this.panelCenter.Size = new System.Drawing.Size(1000, 360);
            this.panelCenter.TabIndex = 2;
            // 
            // dataGridViewMonthly
            // 
            this.dataGridViewMonthly.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewMonthly.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.dataGridViewMonthly.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewMonthly.Location = new System.Drawing.Point(30, 245);
            this.dataGridViewMonthly.Name = "dataGridViewMonthly";
            this.dataGridViewMonthly.ReadOnly = true;
            this.dataGridViewMonthly.RowHeadersVisible = false;
            this.dataGridViewMonthly.RowTemplate.Height = 30;
            this.dataGridViewMonthly.Size = new System.Drawing.Size(720, 100);
            this.dataGridViewMonthly.TabIndex = 10;
            // 
            // lblMonthly
            // 
            this.lblMonthly.AutoSize = true;
            this.lblMonthly.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonthly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(54)))), ((int)(((byte)(33)))));
            this.lblMonthly.Location = new System.Drawing.Point(30, 220);
            this.lblMonthly.Name = "lblMonthly";
            this.lblMonthly.Size = new System.Drawing.Size(146, 17);
            this.lblMonthly.TabIndex = 9;
            this.lblMonthly.Text = "Доход по месяцам";
            // 
            // dataGridViewPopular
            // 
            this.dataGridViewPopular.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.dataGridViewPopular.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewPopular.Location = new System.Drawing.Point(350, 45);
            this.dataGridViewPopular.Name = "dataGridViewPopular";
            this.dataGridViewPopular.ReadOnly = true;
            this.dataGridViewPopular.RowHeadersVisible = false;
            this.dataGridViewPopular.RowTemplate.Height = 30;
            this.dataGridViewPopular.Size = new System.Drawing.Size(400, 150);
            this.dataGridViewPopular.TabIndex = 8;
            // 
            // lblPopular
            // 
            this.lblPopular.AutoSize = true;
            this.lblPopular.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblPopular.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(54)))), ((int)(((byte)(33)))));
            this.lblPopular.Location = new System.Drawing.Point(350, 20);
            this.lblPopular.Name = "lblPopular";
            this.lblPopular.Size = new System.Drawing.Size(204, 17);
            this.lblPopular.TabIndex = 7;
            this.lblPopular.Text = "Популярные направления";
            // 
            // dataGridViewStatus
            // 
            this.dataGridViewStatus.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.dataGridViewStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewStatus.Location = new System.Drawing.Point(30, 45);
            this.dataGridViewStatus.Name = "dataGridViewStatus";
            this.dataGridViewStatus.ReadOnly = true;
            this.dataGridViewStatus.RowHeadersVisible = false;
            this.dataGridViewStatus.RowTemplate.Height = 30;
            this.dataGridViewStatus.Size = new System.Drawing.Size(280, 150);
            this.dataGridViewStatus.TabIndex = 6;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(54)))), ((int)(((byte)(33)))));
            this.lblStatus.Location = new System.Drawing.Point(30, 20);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(182, 17);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Статусы бронирований";
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.panelBottom.Controls.Add(this.btnClose);
            this.panelBottom.Controls.Add(this.btnRefresh);
            this.panelBottom.Controls.Add(this.btnExportBookings);
            this.panelBottom.Controls.Add(this.btnExportDestinations);
            this.panelBottom.Controls.Add(this.btnExportClients);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 500);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(30, 10, 30, 20);
            this.panelBottom.Size = new System.Drawing.Size(1000, 80);
            this.panelBottom.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(164)))), ((int)(((byte)(132)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(54)))), ((int)(((byte)(33)))));
            this.btnClose.Location = new System.Drawing.Point(870, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 40);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(750, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 40);
            this.btnRefresh.TabIndex = 14;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnExportBookings
            // 
            this.btnExportBookings.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnExportBookings.BackColor = System.Drawing.Color.Maroon;
            this.btnExportBookings.FlatAppearance.BorderSize = 0;
            this.btnExportBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportBookings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportBookings.ForeColor = System.Drawing.Color.White;
            this.btnExportBookings.Location = new System.Drawing.Point(450, 20);
            this.btnExportBookings.Name = "btnExportBookings";
            this.btnExportBookings.Size = new System.Drawing.Size(180, 40);
            this.btnExportBookings.TabIndex = 13;
            this.btnExportBookings.Text = "Экспорт бронирований";
            this.btnExportBookings.UseVisualStyleBackColor = false;
            this.btnExportBookings.Click += new System.EventHandler(this.BtnExportBookings_Click);
            // 
            // btnExportDestinations
            // 
            this.btnExportDestinations.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnExportDestinations.BackColor = System.Drawing.Color.Brown;
            this.btnExportDestinations.FlatAppearance.BorderSize = 0;
            this.btnExportDestinations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportDestinations.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportDestinations.ForeColor = System.Drawing.Color.White;
            this.btnExportDestinations.Location = new System.Drawing.Point(230, 20);
            this.btnExportDestinations.Name = "btnExportDestinations";
            this.btnExportDestinations.Size = new System.Drawing.Size(200, 40);
            this.btnExportDestinations.TabIndex = 12;
            this.btnExportDestinations.Text = "Экспорт направлений";
            this.btnExportDestinations.UseVisualStyleBackColor = false;
            this.btnExportDestinations.Click += new System.EventHandler(this.BtnExportDestinations_Click);
            // 
            // btnExportClients
            // 
            this.btnExportClients.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnExportClients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnExportClients.FlatAppearance.BorderSize = 0;
            this.btnExportClients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportClients.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportClients.ForeColor = System.Drawing.Color.White;
            this.btnExportClients.Location = new System.Drawing.Point(30, 20);
            this.btnExportClients.Name = "btnExportClients";
            this.btnExportClients.Size = new System.Drawing.Size(180, 40);
            this.btnExportClients.TabIndex = 11;
            this.btnExportClients.Text = "Экспорт клиентов";
            this.btnExportClients.UseVisualStyleBackColor = false;
            this.btnExportClients.Click += new System.EventHandler(this.BtnExportClients_Click);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1000, 580);
            this.Controls.Add(this.panelCenter);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TravelLatte - Отчеты";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.panelCenter.ResumeLayout(false);
            this.panelCenter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMonthly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPopular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStatus)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalClients;
        private System.Windows.Forms.Label lblTotalDestinations;
        private System.Windows.Forms.Label lblTotalBookings;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblPopular;
        private System.Windows.Forms.Label lblMonthly;
        private System.Windows.Forms.DataGridView dataGridViewStatus;
        private System.Windows.Forms.DataGridView dataGridViewPopular;
        private System.Windows.Forms.DataGridView dataGridViewMonthly;
        private System.Windows.Forms.Button btnExportClients;
        private System.Windows.Forms.Button btnExportDestinations;
        private System.Windows.Forms.Button btnExportBookings;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
    }
}
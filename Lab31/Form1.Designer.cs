namespace Lab31
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvProcesses;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colMachine;
        private System.Windows.Forms.ColumnHeader colStart;
        private System.Windows.Forms.ColumnHeader colMemory;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miInfo;
        private System.Windows.Forms.ToolStripMenuItem miThreads;
        private System.Windows.Forms.ToolStripMenuItem miModules;
        private System.Windows.Forms.ToolStripMenuItem miKill;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lvProcesses = new System.Windows.Forms.ListView();
            this.colId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMachine = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStart = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMemory = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.miThreads = new System.Windows.Forms.ToolStripMenuItem();
            this.miModules = new System.Windows.Forms.ToolStripMenuItem();
            this.miKill = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvProcesses
            // 
            this.lvProcesses.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colId,
            this.colName,
            this.colMachine,
            this.colStart,
            this.colMemory});
            this.lvProcesses.ContextMenuStrip = this.contextMenuStrip1;
            this.lvProcesses.FullRowSelect = true;
            this.lvProcesses.GridLines = true;
            this.lvProcesses.HideSelection = false;
            this.lvProcesses.Location = new System.Drawing.Point(12, 58);
            this.lvProcesses.MultiSelect = false;
            this.lvProcesses.Name = "lvProcesses";
            this.lvProcesses.Size = new System.Drawing.Size(960, 460);
            this.lvProcesses.TabIndex = 0;
            this.lvProcesses.UseCompatibleStateImageBehavior = false;
            this.lvProcesses.View = System.Windows.Forms.View.Details;
            this.lvProcesses.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lvProcesses_MouseDoubleClick);
            // 
            // colId
            // 
            this.colId.Text = "ID";
            this.colId.Width = 80;
            // 
            // colName
            // 
            this.colName.Text = "Назва процесу";
            this.colName.Width = 220;
            // 
            // colMachine
            // 
            this.colMachine.Text = "Комп\'ютер";
            this.colMachine.Width = 140;
            // 
            // colStart
            // 
            this.colStart.Text = "Час запуску";
            this.colStart.Width = 220;
            // 
            // colMemory
            // 
            this.colMemory.Text = "Virtual Memory";
            this.colMemory.Width = 180;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miInfo,
            this.miThreads,
            this.miModules,
            this.miKill});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(206, 92);
            // 
            // miInfo
            // 
            this.miInfo.Name = "miInfo";
            this.miInfo.Size = new System.Drawing.Size(205, 22);
            this.miInfo.Text = "Інформація про процес";
            this.miInfo.Click += new System.EventHandler(this.miInfo_Click);
            // 
            // miThreads
            // 
            this.miThreads.Name = "miThreads";
            this.miThreads.Size = new System.Drawing.Size(205, 22);
            this.miThreads.Text = "Потоки процесу";
            this.miThreads.Click += new System.EventHandler(this.miThreads_Click);
            // 
            // miModules
            // 
            this.miModules.Name = "miModules";
            this.miModules.Size = new System.Drawing.Size(205, 22);
            this.miModules.Text = "Модулі процесу";
            this.miModules.Click += new System.EventHandler(this.miModules_Click);
            // 
            // miKill
            // 
            this.miKill.Name = "miKill";
            this.miKill.Size = new System.Drawing.Size(205, 22);
            this.miKill.Text = "Зупинити процес";
            this.miKill.Click += new System.EventHandler(this.miKill_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(12, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(158, 12);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(180, 32);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Експорт у TXT";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(984, 531);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lvProcesses);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Процеси";
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
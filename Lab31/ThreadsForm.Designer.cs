namespace Lab31
{
    partial class ThreadsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvThreads;
        private System.Windows.Forms.ColumnHeader colThreadId;
        private System.Windows.Forms.ColumnHeader colPriority;
        private System.Windows.Forms.ColumnHeader colPriorityLevel;
        private System.Windows.Forms.ColumnHeader colThreadStart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lvThreads = new System.Windows.Forms.ListView();
            this.colThreadId = new System.Windows.Forms.ColumnHeader();
            this.colPriority = new System.Windows.Forms.ColumnHeader();
            this.colPriorityLevel = new System.Windows.Forms.ColumnHeader();
            this.colThreadStart = new System.Windows.Forms.ColumnHeader();
            this.SuspendLayout();
            // 
            // lvThreads
            // 
            this.lvThreads.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colThreadId,
            this.colPriority,
            this.colPriorityLevel,
            this.colThreadStart});
            this.lvThreads.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvThreads.FullRowSelect = true;
            this.lvThreads.GridLines = true;
            this.lvThreads.HideSelection = false;
            this.lvThreads.Location = new System.Drawing.Point(0, 0);
            this.lvThreads.Name = "lvThreads";
            this.lvThreads.Size = new System.Drawing.Size(800, 400);
            this.lvThreads.TabIndex = 0;
            this.lvThreads.UseCompatibleStateImageBehavior = false;
            this.lvThreads.View = System.Windows.Forms.View.Details;
            // 
            // colThreadId
            // 
            this.colThreadId.Text = "Thread ID";
            this.colThreadId.Width = 120;
            // 
            // colPriority
            // 
            this.colPriority.Text = "Current Priority";
            this.colPriority.Width = 150;
            // 
            // colPriorityLevel
            // 
            this.colPriorityLevel.Text = "Priority Level";
            this.colPriorityLevel.Width = 180;
            // 
            // colThreadStart
            // 
            this.colThreadStart.Text = "Start Time";
            this.colThreadStart.Width = 220;
            // 
            // ThreadsForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 400);
            this.Controls.Add(this.lvThreads);
            this.Name = "ThreadsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Потоки процесу";
            this.ResumeLayout(false);
        }
    }
}
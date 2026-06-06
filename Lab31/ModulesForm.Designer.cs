namespace Lab31
{
    partial class ModulesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvModules;
        private System.Windows.Forms.ColumnHeader colModuleName;
        private System.Windows.Forms.ColumnHeader colFileName;
        private System.Windows.Forms.ColumnHeader colMemorySize;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lvModules = new System.Windows.Forms.ListView();
            this.colModuleName = new System.Windows.Forms.ColumnHeader();
            this.colFileName = new System.Windows.Forms.ColumnHeader();
            this.colMemorySize = new System.Windows.Forms.ColumnHeader();
            this.SuspendLayout();
            // 
            // lvModules
            // 
            this.lvModules.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colModuleName,
            this.colFileName,
            this.colMemorySize});
            this.lvModules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvModules.FullRowSelect = true;
            this.lvModules.GridLines = true;
            this.lvModules.HideSelection = false;
            this.lvModules.Location = new System.Drawing.Point(0, 0);
            this.lvModules.Name = "lvModules";
            this.lvModules.Size = new System.Drawing.Size(1000, 450);
            this.lvModules.TabIndex = 0;
            this.lvModules.UseCompatibleStateImageBehavior = false;
            this.lvModules.View = System.Windows.Forms.View.Details;
            // 
            // colModuleName
            // 
            this.colModuleName.Text = "Module Name";
            this.colModuleName.Width = 180;
            // 
            // colFileName
            // 
            this.colFileName.Text = "File Name";
            this.colFileName.Width = 620;
            // 
            // colMemorySize
            // 
            this.colMemorySize.Text = "Module Memory Size";
            this.colMemorySize.Width = 160;
            // 
            // ModulesForm
            // 
            this.ClientSize = new System.Drawing.Size(1000, 450);
            this.Controls.Add(this.lvModules);
            this.Name = "ModulesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Модулі процесу";
            this.ResumeLayout(false);
        }
    }
}
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace Lab31
{
    public partial class ModulesForm : Form
    {
        private readonly int processId;

        public ModulesForm(int id)
        {
            InitializeComponent();
            processId = id;
            LoadModules();
        }

        private void LoadModules() // Завантаження модулів процесу
        {
            try
            {
                Process process = Process.GetProcessById(processId);
                lvModules.Items.Clear();

                foreach (ProcessModule module in process.Modules)
                {
                    ListViewItem item = new ListViewItem(module.ModuleName);
                    item.SubItems.Add(module.FileName);

                    try 
                    { 
                        item.SubItems.Add(module.ModuleMemorySize.ToString()); 
                    } 
                    catch 
                    { 
                        item.SubItems.Add("Немає доступу"); 
                    }   

                    lvModules.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }
}
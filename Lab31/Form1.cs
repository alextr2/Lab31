using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Lab31
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadProcesses();
        }

        private void LoadProcesses() // Завантаження процесів
        {
            lvProcesses.Items.Clear();

            var processes = Process.GetProcesses()
                .OrderBy(p => p.ProcessName)
                .ToArray();

            foreach (Process process in processes)  // Виведення інформації про процес
            {
                string startTime;
                string memory;
                string machineName;

                try
                {
                    startTime = process.StartTime.ToString("dd.MM.yyyy HH:mm:ss");
                }
                catch
                {
                    startTime = "Немає доступу";
                }

                try
                {
                    machineName = process.MachineName;
                }
                catch
                {
                    machineName = "Немає доступу";
                }

                try
                {
                    long mem = process.WorkingSet64;
                    memory = (mem / 1024.0 / 1024.0).ToString("F2") + " MB";
                }
                catch
                {
                    memory = "Немає доступу";
                }

                ListViewItem item = new ListViewItem(process.Id.ToString());
                item.SubItems.Add(process.ProcessName);
                item.SubItems.Add(machineName);
                item.SubItems.Add(startTime);
                item.SubItems.Add(memory);
                item.Tag = process.Id;

                lvProcesses.Items.Add(item);
            }
        }

        private Process GetSelectedProcess() // Отримання вибраного процесу
        {
            if (lvProcesses.SelectedItems.Count == 0)
                return null;

            int id = (int)lvProcesses.SelectedItems[0].Tag;
            try
            {
                return Process.GetProcessById(id);
            }
            catch
            {
                return null;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Text files|*.txt";
            saveFileDialog1.FileName = "processes.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog1.FileName))
                {
                    foreach (ListViewItem item in lvProcesses.Items)
                    {
                        writer.WriteLine(
                            $"ID: {item.SubItems[0].Text}; " +
                            $"Name: {item.SubItems[1].Text}; " +
                            $"Machine: {item.SubItems[2].Text}; " +
                            $"Start: {item.SubItems[3].Text}; " +
                            $"VirtualMemory: {item.SubItems[4].Text}");
                    }
                }

                MessageBox.Show("Список процесів експортовано.");
            }
        }

        private void miInfo_Click(object sender, EventArgs e)
        {
            Process process = GetSelectedProcess();
            if (process == null)
            {
                MessageBox.Show("Процес не знайдено.");
                return;
            }

            using (ProcessDetailsForm form = new ProcessDetailsForm(process.Id))
            {
                form.ShowDialog();
            }
        }

        private void miKill_Click(object sender, EventArgs e) 
        {
            Process process = GetSelectedProcess();
            if (process == null)
            {
                MessageBox.Show("Процес не знайдено.");
                return;
            }

            try
            {
                if (MessageBox.Show(
                    $"Зупинити процес {process.ProcessName}?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    process.Kill();
                    process.WaitForExit(2000);
                    LoadProcesses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка зупинки процесу: " + ex.Message);
            }
        }

        private void miThreads_Click(object sender, EventArgs e)
        {
            Process process = GetSelectedProcess();
            if (process == null)
            {
                MessageBox.Show("Процес не знайдено.");
                return;
            }

            using (ThreadsForm form = new ThreadsForm(process.Id))
            {
                form.ShowDialog();
            }
        }

        private void miModules_Click(object sender, EventArgs e)
        {
            Process process = GetSelectedProcess();
            if (process == null)
            {
                MessageBox.Show("Процес не знайдено.");
                return;
            }

            using (ModulesForm form = new ModulesForm(process.Id))
            {
                form.ShowDialog();
            }
        }

        private void lvProcesses_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            miInfo_Click(sender, e);
        }
    }
}
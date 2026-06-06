using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace Lab31
{
    public partial class ThreadsForm : Form
    {
        private readonly int processId;

        public ThreadsForm(int id)
        {
            InitializeComponent();
            processId = id;
            LoadThreads();
        }

        private void LoadThreads() // Завантаження інформації про потоки процесу
        {
            try
            {
                Process process = Process.GetProcessById(processId); // Отримання процесу за ID
                lvThreads.Items.Clear(); // Очищення списку перед завантаженням

                foreach (ProcessThread thread in process.Threads) // Проходження по кожному потоку процесу
                {
                    ListViewItem item = new ListViewItem(thread.Id.ToString());

                    try 
                    {
                        item.SubItems.Add(thread.CurrentPriority.ToString()); 
                    } 
                    catch 
                    { 
                        item.SubItems.Add("Немає доступу"); 
                    }
                    try 
                    { 
                        item.SubItems.Add(thread.PriorityLevel.ToString()); 
                    } 
                    catch 
                    { 
                        item.SubItems.Add("Немає доступу"); 
                    }
                    try 
                    { 
                        item.SubItems.Add(thread.StartTime.ToString()); 
                    } 
                    catch 
                    { 
                        item.SubItems.Add("Немає доступу"); 
                    }

                    lvThreads.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }
}
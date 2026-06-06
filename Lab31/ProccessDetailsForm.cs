using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Lab31
{
    public partial class ProcessDetailsForm : Form
    {
        private readonly int processId;

        public ProcessDetailsForm(int id)
        {
            InitializeComponent();
            processId = id;
            LoadProcessInfo();
        }

        private void LoadProcessInfo() // Завантаження інформації про процес
        {
            try
            {
                Process process = Process.GetProcessById(processId); // Отримання процесу за ID
                StringBuilder sb = new StringBuilder(); // Використання StringBuilder для формування тексту

                sb.AppendLine("Інформація про процес");
                sb.AppendLine("----------------------------");
                sb.AppendLine("ID: " + process.Id);
                sb.AppendLine("Name: " + process.ProcessName);

                try 
                { 
                    sb.AppendLine("MachineName: " + process.MachineName);
                } 
                catch 
                { 
                    sb.AppendLine("MachineName: Немає доступу"); 
                }
                try 
                {
                    sb.AppendLine("StartTime: " + process.StartTime); 
                } 
                catch 
                { 
                    sb.AppendLine("StartTime: Немає доступу"); 
                }
                try 
                { 
                    sb.AppendLine("VirtualMemorySize64: " + process.VirtualMemorySize64); 
                } 
                catch 
                { 
                    sb.AppendLine("VirtualMemorySize64: Немає доступу"); 
                }
                try 
                { 
                    sb.AppendLine("PageMemorySize64: " + process.PagedMemorySize64); 
                } 
                catch 
                { 
                    sb.AppendLine("PageMemorySize64: Немає доступу"); 
                }
                try 
                { 
                    sb.AppendLine("MainModule: " + process.MainModule.FileName); 
                } 
                catch 
                { 
                    sb.AppendLine("MainModule: Немає доступу"); 
                }

                txtInfo.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                txtInfo.Text = "Помилка: " + ex.Message;
            }
        }
    }
}
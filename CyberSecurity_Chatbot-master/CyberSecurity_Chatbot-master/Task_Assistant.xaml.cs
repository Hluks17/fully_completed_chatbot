using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CyberSecurity_Chatbot
{
    public partial class Task_Assistant : Window
    {
        public Task_Assistant()
        {
            InitializeComponent();
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            string task = TaskInputBox.Text;
            DateTime? reminder = ReminderDatePicker.SelectedDate;

            if (string.IsNullOrWhiteSpace(task))
            {
                MessageBox.Show("Please enter a task.");
                return;
            }

            string taskDisplay = task;
            if (reminder.HasValue)
            {
                taskDisplay += $" (Reminder: {reminder.Value.ToShortDateString()})";
            }

            TaskListBox.Items.Add(taskDisplay);
            TaskInputBox.Clear();
            ReminderDatePicker.SelectedDate = null;
        }
    }
}

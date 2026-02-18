using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;



namespace CyberSecurity_Chatbot
{
    public partial class MainWindow : Window
    {
        // Public reference to Activity Log window for logging from other features
        public Activity_Log ActivityLogWindow { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            ActivityLogWindow = new Activity_Log();
        }

        private void OpenTaskAssistant_Click(object sender, RoutedEventArgs e)
        {
            Task_Assistant taskAssistantWindow = new Task_Assistant();
            taskAssistantWindow.Show();

            ActivityLogWindow?.AddLogEntry("Opened Task Assistant");
        }

        private void OpenQuiz_Click(object sender, RoutedEventArgs e)
        {
            Quiz quizWindow = new Quiz();
            quizWindow.Show();

            ActivityLogWindow?.AddLogEntry("Opened Cybersecurity Quiz");
        }

        private void OpenActivityLog_Click(object sender, RoutedEventArgs e)
        {
            ActivityLogWindow.Show();
        }

        private void OpenChatbotInteraction_Click(object sender, RoutedEventArgs e)
        {
            Chatbot_Interaction chatbotWindow = new Chatbot_Interaction();
            chatbotWindow.Show();

            ActivityLogWindow?.AddLogEntry("Opened Chatbot Interaction");
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Threading.Tasks; // ✅ Required for async Task

namespace CyberSecurity_Chatbot
{
    public partial class Chatbot_Interaction : Window
    {
        private ChatLogic _chatLogic;
        private string _userName;

        public Chatbot_Interaction()
        {
            InitializeComponent();
            AudioPlayer.PlayWelcomeAudio();  // 🔊 Play audio
            AskUserName();                  // 👋 Ask for user's name
        }

        private async void AskUserName()
        {
            await Task.Delay(200); // slight delay for UX
            await TypeChatbotResponse("===============================================================================================================================");
            await TypeChatbotResponse("Hello, my name is AiChat... Please enter your name to begin.");
            await TypeChatbotResponse("===============================================================================================================================");
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessUserInput();
        }

        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ProcessUserInput();
        }

        private async void ProcessUserInput()
        {
            string input = UserInputTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            AppendToChat($"User:-> {input}");
            UserInputTextBox.Clear();

            if (string.IsNullOrEmpty(_userName))
            {
                _userName = input;
                _chatLogic = new ChatLogic(_userName, "");
                await TypeChatbotResponse($"Hello, {_userName}! The topics I can cover are: passwords, phishing, privacy, scams, encryption, system updates, Wi-Fi security, and cyber security.");
                await TypeChatbotResponse("To end chat type exit");
                await TypeChatbotResponse("What is your favorite cybersecurity topic?");
                
                return;
            }

            if (string.IsNullOrEmpty(_chatLogic.FavoriteTopic))
            {
                _chatLogic.FavoriteTopic = input.ToLower();
                await TypeChatbotResponse($"Got it! I’ll remember your favorite topic is {_chatLogic.FavoriteTopic}.");
                await TypeChatbotResponse("What would you like help with today?");
                return;
            }

            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                await TypeChatbotResponse("Thank you for chatting with AiChat. Stay safe online!");
                UserInputTextBox.IsEnabled = false;
                return;
            }

            string response = _chatLogic.GetResponse(input);
            await TypeChatbotResponse(response);
        }

        private void AppendToChat(string message)
        {
            ChatHistoryTextBlock.Text += message + "\n\n";
            ChatHistoryScrollViewer.ScrollToEnd();
        }

        private async Task TypeChatbotResponse(string message)
        {
            ChatHistoryTextBlock.Text += "AiChat:-> ";
            foreach (char c in message)
            {
                ChatHistoryTextBlock.Text += c;
                await Task.Delay(30); // ⏳ Typing speed
                ChatHistoryScrollViewer.ScrollToEnd();
            }
            ChatHistoryTextBlock.Text += "\n\n";
        }
    }
}

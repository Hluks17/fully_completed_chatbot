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
    public partial class Quiz : Window
    {
        private class QuizQuestion
        {
            public string Question { get; set; }
            public List<string> Options { get; set; }
            public int CorrectIndex { get; set; }
        }

        private List<QuizQuestion> questions;
        private int currentQuestionIndex = 0;
        private int score = 0;

        // Track user answers
        private List<int> userAnswers = new List<int>();

        public Quiz()
        {
            InitializeComponent();
            LoadQuestions();
        }

        private void LoadQuestions()
        {
            questions = new List<QuizQuestion>
            {
                new QuizQuestion {
                    Question = "What does 'phishing' refer to in cybersecurity?",
                    Options = new List<string> {
                        "A type of firewall",
                        "Sending fraudulent emails to obtain personal info",
                        "Scanning for viruses",
                        "A way to encrypt data"
                    },
                    CorrectIndex = 1
                },
                new QuizQuestion {
                    Question = "Which of these is a strong password?",
                    Options = new List<string> {
                        "password123",
                        "123456",
                        "MyDog@2024!",
                        "qwerty"
                    },
                    CorrectIndex = 2
                },
                new QuizQuestion {
                    Question = "What is a firewall used for?",
                    Options = new List<string> {
                        "Cooking",
                        "Encrypting files",
                        "Filtering network traffic",
                        "Cracking passwords"
                    },
                    CorrectIndex = 2
                },
                new QuizQuestion {
                    Question = "Which of the following is NOT a malware type?",
                    Options = new List<string> {
                        "Worm",
                        "Trojan",
                        "Firewall",
                        "Ransomware"
                    },
                    CorrectIndex = 2
                },
                new QuizQuestion {
                    Question = "HTTPS in a website URL means:",
                    Options = new List<string> {
                        "The website is secure",
                        "It’s a government website",
                        "It’s a blog",
                        "It’s an offline site"
                    },
                    CorrectIndex = 0
                },
                new QuizQuestion {
                    Question = "Two-factor authentication (2FA) provides:",
                    Options = new List<string> {
                        "More advertisements",
                        "Less secure login",
                        "An extra layer of security",
                        "Faster login times"
                    },
                    CorrectIndex = 2
                },
                new QuizQuestion {
                    Question = "Which one is a safe browsing habit?",
                    Options = new List<string> {
                        "Clicking unknown links in emails",
                        "Using the same password everywhere",
                        "Updating software regularly",
                        "Ignoring software updates"
                    },
                    CorrectIndex = 2
                },
                new QuizQuestion {
                    Question = "What is social engineering?",
                    Options = new List<string> {
                        "A type of coding language",
                        "Manipulating people to give up confidential info",
                        "Social media app",
                        "Website encryption method"
                    },
                    CorrectIndex = 1
                },
                new QuizQuestion {
                    Question = "Which of the following can help prevent identity theft?",
                    Options = new List<string> {
                        "Sharing passwords with friends",
                        "Posting your birthday online",
                        "Using public Wi-Fi for banking",
                        "Shredding personal documents"
                    },
                    CorrectIndex = 3
                },
                new QuizQuestion {
                    Question = "What does VPN stand for?",
                    Options = new List<string> {
                        "Virtual Private Network",
                        "Very Personal Number",
                        "Verified Protection Node",
                        "Virtual Protection Net"
                    },
                    CorrectIndex = 0
                }
            };
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            StartQuiz.Visibility = Visibility.Visible;
        }

        private void StartQuiz_Click(object sender, RoutedEventArgs e)
        {
            currentQuestionIndex = 0;
            score = 0;
            userAnswers.Clear();

            StartQuiz.Visibility = Visibility.Collapsed;
            RestartQuiz.Visibility = Visibility.Collapsed;
            QuizFeedbackText.Text = "";
            ScoreText.Text = $"Score: 0 / {questions.Count}";

            ShowQuestion();
        }

        private void ShowQuestion()
        {
            if (currentQuestionIndex >= questions.Count)
            {
                EndQuiz();
                return;
            }

            var q = questions[currentQuestionIndex];
            QuestionText.Text = q.Question;
            OptionA.Content = q.Options[0];
            OptionB.Content = q.Options[1];
            OptionC.Content = q.Options[2];
            OptionD.Content = q.Options[3];

            // Reset selections
            OptionA.IsChecked = false;
            OptionB.IsChecked = false;
            OptionC.IsChecked = false;
            OptionD.IsChecked = false;

            QuestionText.Visibility = Visibility.Visible;
            OptionsPanel.Visibility = Visibility.Visible;
            SubmitAnswer.Visibility = Visibility.Visible;
        }

        private void SubmitAnswer_Click(object sender, RoutedEventArgs e)
        {
            int selected = -1;
            if (OptionA.IsChecked == true) selected = 0;
            else if (OptionB.IsChecked == true) selected = 1;
            else if (OptionC.IsChecked == true) selected = 2;
            else if (OptionD.IsChecked == true) selected = 3;

            if (selected == -1)
            {
                QuizFeedbackText.Text = "Please select an answer!";
                return;
            }

            userAnswers.Add(selected);
            if (selected == questions[currentQuestionIndex].CorrectIndex)
            {
                score++;
                QuizFeedbackText.Text = "Correct!";
            }
            else
            {
                QuizFeedbackText.Text = $"Incorrect.";
            }

            ScoreText.Text = $"Score: {score} / {questions.Count}";
            currentQuestionIndex++;
            ShowQuestion();
        }

        private void EndQuiz()
        {
            SubmitAnswer.Visibility = Visibility.Collapsed;
            QuestionText.Visibility = Visibility.Collapsed;
            OptionsPanel.Visibility = Visibility.Collapsed;
            RestartQuiz.Visibility = Visibility.Visible;

            string result = $"Quiz Completed!\nYour score: {score} / {questions.Count}\n\n";

            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                if (userAnswers[i] != q.CorrectIndex)
                {
                    result += $"❌ Q{i + 1}: {q.Question}\n";
                    result += $"Your answer: {q.Options[userAnswers[i]]}\n";
                    result += $"Correct answer: {q.Options[q.CorrectIndex]}\n\n";
                }
            }

            if (score == questions.Count)
            {
                result += "🎉 Perfect! Well done!";
            }

            QuizFeedbackText.Text = result;
        }

        private void RestartQuiz_Click(object sender, RoutedEventArgs e)
        {
            StartQuiz_Click(sender, e);
        }
    }
}


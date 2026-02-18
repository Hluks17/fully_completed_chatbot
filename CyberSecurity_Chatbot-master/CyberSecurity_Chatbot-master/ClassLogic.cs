using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace CyberSecurity_Chatbot
{
    public class ChatLogic
    {
        public string UserName { get; private set; }
        public string FavoriteTopic { get; set; }

        private readonly Dictionary<string, string[]> _topicTips;
        private readonly string[] _defaultResponses;
        private readonly Dictionary<string, string> _sentimentMap;
        private readonly HashSet<string> _ignoreWords;
        private readonly Random _rand;

        public ChatLogic(string userName, string favoriteTopic)
        {
            UserName = userName;
            FavoriteTopic = favoriteTopic;
            _rand = new Random();

            _ignoreWords = new HashSet<string> {
                "tell", "me", "about", "is", "how", "can", "help", "define", "what", "explain", "your",
                "online", "give", "tip", "tips", "on", "a", "s", "great", "good", "my", "i"
            };

            _sentimentMap = new Dictionary<string, string>
            {
                {"worried", "It's completely understandable to feel that way. Let me share some helpful advice."},
                {"frustrated", "I'm here to help. Cybersecurity can be tricky, but we’ll work through it."},
                {"curious", "Great to hear you're interested! Here's something that might answer your curiosity."},
                {"scared", "It's okay to feel scared — threats can be intimidating, but being informed is your best defense."},
                {"confused", "No worries! Let’s simplify it step by step."}
            };

            _defaultResponses = new[]
            {
                "I'm not sure I understood that. Could you try rephrasing?",
                
                $"{UserName}, I'm still learning. Try asking about a topic related to Cybersecurity."
            };

            _topicTips = new Dictionary<string, string[]>
            {
                ["phishing"] = new[] {
                    "Be cautious of emails asking for personal info.",
                    "Hover over links to check URLs before clicking.",
                    "Never download attachments from unknown sources.",
                    "Verify email sender addresses before replying."
                },
                ["passwords"] = new[] {
                    "Use a long passphrase with symbols and numbers.",
                    "Never reuse passwords across sites.",
                    "Change your passwords regularly.",
                    "Use a password manager for safety."
                },
                ["safe browsing"] = new[] {
                    "Use a secure browser and enable pop-up blockers.",
                    "Ensure websites start with HTTPS.",
                    "Avoid personal logins on public Wi-Fi.",
                    "Don’t click on suspicious pop-ups or ads."
                },
                ["scam"] = new[] {
                    "Scammers may pose as people you trust. Always verify.",
                    "Don’t fall for urgent or fear-based messages.",
                    "Ignore messages promising prizes or asking money upfront."
                },
                ["cybersecurity"] = new[] {
                    "Cybersecurity protects your data from digital attacks.",
                    "It includes passwords, encryption, antivirus, and awareness.",
                    "Update your software to avoid exploits."
                },
                ["wifi security"] = new[] {
                    "Secure your router with a strong password.",
                    "Disable remote access to your Wi-Fi settings.",
                    "Change the default SSID to something unique.",
                    "Keep firmware updated."
                },
                ["system and updates"] = new[] {
                    "Software updates fix security flaws.",
                    "Updates can improve performance and features.",
                    "Install them regularly to stay safe."
                },
                ["encryption"] = new[] {
                    "Encryption protects your data by scrambling it.",
                    "Only people with the right key can read encrypted data.",
                    "It’s used in secure messaging, banking, and more."
                },
                ["privacy"] = new[] {
                    "Privacy means keeping your personal data safe.",
                    "Limit what you share online.",
                    "Use privacy settings on social media."
                }
            };
        }

        public string GetResponse(string userInput)
        {
            userInput = userInput.ToLower();

            foreach (var pair in _sentimentMap)
            {
                if (userInput.Contains(pair.Key))
                {
                    return pair.Value;
                }
            }

            string[] words = userInput.Split(' ');
            string keyword = string.Join(" ", words.Where(w => !_ignoreWords.Contains(w))).Trim();

            foreach (var topic in _topicTips.Keys)
            {
                if (keyword.Contains(topic) || topic.Contains(keyword))
                {
                    var tips = _topicTips[topic];
                    return tips[_rand.Next(tips.Length)];
                }
            }

            return _defaultResponses[_rand.Next(_defaultResponses.Length)];
        }
    }
}

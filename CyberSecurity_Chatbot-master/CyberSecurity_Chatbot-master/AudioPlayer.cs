using System;
using System.IO;
using System.Media;

namespace CyberSecurity_Chatbot
{
    public static class AudioPlayer
    {
        public static void PlayWelcomeAudio()
        {
            try
            {
                // Get base directory (project folder during runtime)
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // Replace bin\Debug\net8.0-windows or similar to get to root folder
                string projectRoot = baseDir.Replace("bin\\Debug\\net8.0-windows", "").Replace("bin\\Debug\\", "");

                // Combine the path with the filename
                string fullPath = Path.Combine(projectRoot, "welcome.wav");

                // Check if file exists
                if (!File.Exists(fullPath))
                {
                    System.Windows.MessageBox.Show("Audio file not found: " + fullPath);
                    return;
                }

                // Play the audio using SoundPlayer
                using (SoundPlayer player = new SoundPlayer(fullPath))
                {
                    player.PlaySync();  // Waits until it finishes playing
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Audio error: " + ex.Message);
            }
        }
    }
}


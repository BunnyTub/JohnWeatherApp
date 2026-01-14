using john_weather.Properties;
using MineStatLib;
using System;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace john_weather
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private bool WasTheyOnline = false;

        private async void CheckServerForJohn_Tick(object sender, EventArgs e)
        {
            Text = "John Weather Checker (Checking...)";
            try
            {
                if (CheckServerForJohn.Interval != 20000) CheckServerForJohn.Interval = 20000;

                var minecraftStats = new MineStat("play.resistancecraft.net", 25565, 3, SlpProtocol.Automatic);

                bool UserFound = false;

                foreach (var player in minecraftStats.PlayerList)
                {
                    if (player.Trim() == UsernameInput.Text.Trim())
                    {
                        if (!WasTheyOnline)
                        {
                            await Task.Run(() => new SoundPlayer(Resources.siren).Play());
                            NotificationIcon.BalloonTipText = "I'm on ResistanceCraft, good luck! :)";
                            NotificationIcon.ShowBalloonTip(10000);
                        }
                        WasTheyOnline = true;
                        UserFound = true;
                        //CheckServerForJohn.Interval = 120000;
                    }
                }

                if (!UserFound) WasTheyOnline = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error happened. {ex.Message}", "John Weather", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Text = "John Weather Checker";
        }

        private void JohnForm_Click(object sender, EventArgs e)
        {
        }

        private void CheckButton_Click(object sender, EventArgs e)
        {
            try
            {
                var minecraftStats = new MineStat("play.resistancecraft.net", 25565, 3, SlpProtocol.Automatic);

                bool isTrue = false;

                foreach (var player in minecraftStats.PlayerList)
                {
                    if (player.Trim() == UsernameInput.Text.Trim())
                    {
                        isTrue = true;
                        new SoundPlayer(Resources.siren).Play();
                        NotificationIcon.BalloonTipText = "I'm on ResistanceCraft :)";
                        NotificationIcon.ShowBalloonTip(10000);
                    }
                }

                if (!isTrue)
                {
                    MessageBox.Show("The user is not online right now.", "John Weather", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error happened. {ex.Message}", "John Weather", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
            }
        }

        private void NotificationIcon_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
        }

        private void NotificationIcon_BalloonTipClicked(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
        }
    }
}

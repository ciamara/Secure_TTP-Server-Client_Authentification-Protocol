using Microsoft.VisualBasic.Logging;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System;

namespace SCS_client
{
    public partial class Form1 : Form
    {

        private const string TTPAddress = "127.0.0.1";
        private const int TTPPort = 5000;
        private const int ServerPort = 6000;

        private List<Recipe> allRecipes = new List<Recipe>();
        private List<int> heartedIds = new List<int>();
        public Form1()
        {
            InitializeComponent();

            Task.Run(() => StartListener(TTPPort, "TTP"));
            Task.Run(() => StartListener(ServerPort, "Server"));
        }

        private async Task StartListener(int port, string sender)
        {
            try
            {
                TcpListener listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                Log($"Listening for messages from {sender} on port {port}...");

                while (true)
                {
                    using (TcpClient client = await listener.AcceptTcpClientAsync())
                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] buffer = new byte[1024];
                        int receivedBytes = await stream.ReadAsync(buffer, 0, buffer.Length);

                        if (receivedBytes > 0)
                        {
                            string receivedMessage = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                            Log($"Received: {receivedMessage} from {sender}");
                        }
                    }
                }
            } catch (Exception ex)
            {
                Log($"[Error] {sender} listener failed: {ex.Message}");
            }
        }

        public void SendToTTP(string message)
        {
            try
            {
                using (TcpClient client = new TcpClient(TTPAddress, TTPPort))
                using (NetworkStream stream = client.GetStream())
                {
                    Log($"Connecting to TTP at {TTPAddress}:{TTPPort}...");

                    byte[] dataToSend = Encoding.UTF8.GetBytes(message);

                    stream.Write(dataToSend, 0, dataToSend.Length);

                    Log($"Sent: '{message}' ({dataToSend.Length} bytes)");

                    Log("Message sent successfully.");
                }
            }
            catch (Exception ex)
            {
                Log($"Error communicating with TTP: {ex.Message}");
            }
        }

        private void MoveIndicator(Control btn)
        {
            navPanel.Top = btn.Top;

        }

        private void AllRecipesBtn_Click(object sender, MouseEventArgs e)
        {
            MoveIndicator((Control)sender);
        }

        private void LikedRecipesBtn_Click(object sender, MouseEventArgs e)
        {
            MoveIndicator((Control)sender);
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            //if (userRsa == null)
            //{
            //    Log("User not authenticated.");
            //}
            //else
            //{
            //    Log("Login initialized...");
            //}

        }

        private void UpdateAuthStatus(bool isAuthenticated)
        {
            if (isAuthenticated)
            {
                LockIcon.Image = Properties.Resources.padlock_green;
            }
            else
            {
                LockIcon.Image = Properties.Resources.padlock_red; ;
            }
        }

        private void Log(String message)
        {
            if (LogBox.InvokeRequired)
            {
                LogBox.Invoke(new Action(() => Log(message)));
                return;
            }

            LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private void AuthenticationBtn_Click(object sender, EventArgs e)
        {
            Log("Starting Authentification.");

            SendToTTP("Hello! <3333");

            UpdateAuthStatus(true);

            Log("Authentification completed successfully.");

        }
    }
}

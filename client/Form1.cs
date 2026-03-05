using Microsoft.VisualBasic.Logging;
using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using SCS_Shared;

namespace SCS_client
{
    public partial class Form1 : Form
    {

        private List<Recipe> allRecipes = new List<Recipe>();
        private List<int> heartedIds = new List<int>();

        private RSA UserRsa;
        private string PublicRsaKey;

        private string EncryptedID;

        public Form1()
        {
            InitializeComponent();

            Task.Run(() => StartListener(Config.TtpPort, "TTP"));
            Task.Run(() => StartListener(Config.ServerPort, "Server"));
        }

        // listeners for messages from server/ttp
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

                            switch (receivedMessage)
                            {
                                case "public_key":

                                    GenerateAndEncryptID();
                                    GenerateRSAKeys();
                                    NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, EncryptedID);
                                    NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, PublicRsaKey);
                                    break;

                                case "certificate":

                                    break;

                                case "auth_successful":

                                    UpdateAuthStatus(true);
                                    break;

                            }
                        }
                    }
                }
            } catch (Exception ex)
            {
                Log($"[Error] {sender} listener failed: {ex.Message}");
            }
        }

        // generating and encrypting client ID
        public void GenerateAndEncryptID()
        {

        }

        // generating RSA key pair
        public void GenerateRSAKeys()
        {
            try
            {
                // 4096-bit 
                UserRsa = RSA.Create(4096);

                byte[] publicKeyBytes = UserRsa.ExportSubjectPublicKeyInfo();
                PublicRsaKey = Convert.ToBase64String(publicKeyBytes);

                Log("Generated RSA 4096-bit key pair.");
            }
            catch (Exception ex)
            {
                Log($"Error generating RSA keys: {ex.Message}");
            }
        }

        // indicator of chosen page (liked/all recipes)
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
            Log("Initiating login & registration to the ttp.");

            // initiaing ttp registration
            NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, "start_registration");

        }

        // updating padlock icon ( if authenticated successfully)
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

        // logging in the application main window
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
            //Log("Starting Authentification.");

            //NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, "Hello! <3333");

            //UpdateAuthStatus(true);

            //Log("Authentification completed successfully.");

        }
    }
}

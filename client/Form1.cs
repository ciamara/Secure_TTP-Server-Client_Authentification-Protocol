using Microsoft.VisualBasic.Logging;
using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Text.Json;

using SCS_Shared;

namespace SCS_client
{
    public partial class Form1 : Form
    {

        private List<Recipe> allRecipes = new List<Recipe>();
        private List<int> heartedIds = new List<int>();

        private RSA UserRsa;
        private string PublicRsaKey;

        private string TTPPublicKeyBase64 = "";

        string encryptedIDBase64;

        private string username;

        private string certificateBase64;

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
                        byte[] buffer = new byte[2048];
                        int receivedBytes = await stream.ReadAsync(buffer, 0, buffer.Length);

                        if (receivedBytes > 0)
                        {
                            string receivedJson = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                            var baseMsg = JsonSerializer.Deserialize<BaseMessage>(receivedJson);
                            Log($"Received: {baseMsg.MessageType} from {sender}");

                            switch (baseMsg.MessageType)
                            {
                                case "TtpPublicKeyResponse":
                                    var res1 = JsonSerializer.Deserialize<TtpPublicKeyResponse>(receivedJson);
                                    TTPPublicKeyBase64 = res1.TtpPublicKey;
                                    GenerateAndEncryptID();
                                    GenerateRSAKeys();

                                    var registrationRequest = new RegistrationRequest(EncryptedId: encryptedIDBase64, PublicKey: PublicRsaKey, sender: "client");
                                    string jsonToSend = JsonSerializer.Serialize(registrationRequest);
                                    await NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, jsonToSend);

                                    break;

                                case "RegistrationResponse":
                                    var res2 = JsonSerializer.Deserialize<RegistrationResponse>(receivedJson);
                                    certificateBase64 = res2.Certificate;
                                    UpdateAuthStatus(true);
                                    break;

                                case "UserAuthChallenge":
                                    var userAuthResponse = new UserAuthResponse(encryptedIDBase64, certificateBase64);
                                    string jsonToSend2 = JsonSerializer.Serialize(userAuthResponse);
                                    NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, jsonToSend2);
                                    break;
                                case "SessionKeyDistribution":
                                    Log("it works yipeeeee :3");
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"[Error] {sender} listener failed: {ex.Message}");
            }
        }

        // generating and encrypting client ID
        public void GenerateAndEncryptID()
        {
            if (string.IsNullOrEmpty(TTPPublicKeyBase64))
            {
                Log("Error: TTP Public Key not available yet.");
                return;
            }

            try
            {
                // generating ID using SHA256
                string rawIdSource = Environment.MachineName + username;
                byte[] hashBytes;
                using (SHA256 sha256 = SHA256.Create())
                {
                    hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawIdSource));
                }
                string clientID = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                Log($"Generated Secure ID: {clientID}");

                // setting up rsa with ttp's public key
                using (RSA ttpRsa = RSA.Create())
                {
                    ttpRsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(TTPPublicKeyBase64), out _);

                    // encrypting ID with ttp public key
                    byte[] idBytes = Encoding.UTF8.GetBytes(clientID);
                    byte[] encryptedId = ttpRsa.Encrypt(idBytes, RSAEncryptionPadding.OaepSHA256);

                    Log("Encrypted ID successfully.");

                    encryptedIDBase64 = Convert.ToBase64String(encryptedId);
                }
            }
            catch (Exception ex)
            {
                Log($"Encryption error: {ex.Message}");
            }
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

            username = usernameBox.Text;
            Log($"Username:{username}");

            var publicKeyRequest = new TtpPublicKeyRequest();
            string jsonToSend = JsonSerializer.Serialize(publicKeyRequest);
            // initiaing ttp registration
            NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, jsonToSend);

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

        private void ServiceRequestBtn_Click(object sender, EventArgs e)
        {
            var serviceRequest = new ServiceRequest(encryptedIDBase64, "Recipes");
            string jsonToSend = JsonSerializer.Serialize(serviceRequest);

            // initiaing service request
            NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend);
        }
    }
}

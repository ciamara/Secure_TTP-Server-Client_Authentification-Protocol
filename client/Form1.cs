using Microsoft.VisualBasic.Logging;
using SCS_Shared;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using System;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SCS_client
{
    public partial class Form1 : Form
    {

        private List<Recipe> currentRecipes;
        private List<Recipe> heartedRecipes = new List<Recipe>();

        private Button currentlySelectedRecipe = null;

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

                                case "RecipesResponse":
                                    //var res3 = JsonSerializer.Deserialize<RecipesResponse>(receivedJson);
                                    //GenerateRecipeTiles(res3.recipes);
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
            GenerateRecipeTiles(currentRecipes);
            MoveIndicator((Control)sender);
        }

        private void LikedRecipesBtn_Click(object sender, MouseEventArgs e)
        {
            GenerateRecipeTiles(heartedRecipes);
            MoveIndicator((Control)sender);
        }

        // starts the registration to the ttp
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
        private void Log(string message)
        {
            if (LogBox.InvokeRequired)
            {
                LogBox.Invoke(new Action(() => Log(message)));
                return;
            }

            LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        // handles the recipe request
        private void ServiceRequestBtn_Click(object sender, EventArgs e)
        {
            var serviceRequest = new ServiceRequest(encryptedIDBase64, "Recipes");
            string jsonToSend = JsonSerializer.Serialize(serviceRequest);

            //// initiaing service request
            NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend);

            //LoadRecipesTest();
            //GenerateRecipeTiles(currentRecipes);
        }

        //private void LoadRecipesTest()
        //{
        //    currentRecipes = new List<Recipe>();
        //    Random rnd = new Random();

        //    for (int i = 1; i <= 4; i++)
        //    {
        //        Recipe newRecipe = new Recipe($"Recipe {i}", $"{rnd.Next(15, 60)} mins", false);

        //        //newRecipe.RecipeImage = Image.FromFile($@"C:\Users\kotel\OneDrive\Pulpit\SCS\i{i}.jpg");

        //        currentRecipes.Add(newRecipe);
        //    }
        //}

        // function converting sixlabors.imagesharp into memory stream
        public static MemoryStream ToStream(SixLabors.ImageSharp.Image image)
        {
                var memoryStream = new MemoryStream();

                image.Save(memoryStream, new JpegEncoder());

                memoryStream.Position = 0;

                return memoryStream;
        }

        // function that converts the received list of recipes from server into tiles that can be displayed in the UI
        private void GenerateRecipeTiles(List<Recipe> recipes)
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (Recipe recipeData in recipes)
            {
                Button recipeTile = new Button();

                recipeTile.Size = new System.Drawing.Size(169, 169);
                recipeTile.Margin = new Padding(3);
                recipeTile.Padding = new Padding(0);

                recipeTile.BackColor = System.Drawing.Color.Ivory;
                recipeTile.FlatStyle = FlatStyle.Flat;

                recipeTile.FlatAppearance.BorderColor = System.Drawing.Color.Coral;
                recipeTile.ForeColor = System.Drawing.Color.Coral;
                recipeTile.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
                recipeTile.FlatAppearance.BorderSize = 1;
                recipeTile.Cursor = Cursors.Hand;

                recipeTile.Tag = recipeData;
                recipeTile.Text = $"{recipeData.Title}\n{recipeData.CookingTime}";


                if (recipeData.RecipeImage != null)
                {
                    recipeTile.BackgroundImage = System.Drawing.Image.FromStream(ToStream(recipeData.RecipeImage));
                }

                recipeTile.BackgroundImageLayout = ImageLayout.None;

                recipeTile.TextAlign = ContentAlignment.BottomCenter;

                recipeTile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Ivory;
                recipeTile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Ivory;
                recipeTile.TabStop = false;

                //recipeTile.GotFocus += (s, e) => { flowLayoutPanel1.Focus(); };


                recipeTile.Paint += (sender, e) =>
                {
                    Button btn = sender as Button;
                    Recipe data = btn.Tag as Recipe;

                    if (data != null && data.IsHearted)
                    {
                        using (Font iconFont = new Font("Segoe UI Symbol", 12F, FontStyle.Bold))
                        using (SolidBrush heartBrush = new SolidBrush(System.Drawing.Color.Coral))
                        {
                            e.Graphics.DrawString("❤", iconFont, heartBrush, btn.Width - 25, -3);
                        }
                    }
                };

                recipeTile.Click += Recipe_Click;

                flowLayoutPanel1.Controls.Add(recipeTile);
            }
        }

        // handles selecting the recipe
        private void Recipe_Click(object sender, EventArgs e)
        {
            Button clickedTile = sender as Button;

            if (clickedTile != null && clickedTile.Tag is Recipe clickedRecipe)
            {
                currentlySelectedRecipe = clickedTile;
            }
        }

        // handles liking selected recipe
        private void LikeButton_Click(object sender, EventArgs e)
        {
            if (currentlySelectedRecipe != null && currentlySelectedRecipe.Tag is Recipe selectedRecipe)
            {

                if (!selectedRecipe.IsHearted)
                {
                    selectedRecipe.IsHearted = true;
                    heartedRecipes.Add(selectedRecipe);

                    currentlySelectedRecipe.Invalidate();

                    Log($"Hearted: {selectedRecipe.Title}");
                }
                else
                {
                    selectedRecipe.IsHearted = false;
                    heartedRecipes.Remove(selectedRecipe);
                    GenerateRecipeTiles(heartedRecipes);

                    //currentlySelectedRecipe.Invalidate();
                    Log($"Unhearted: {selectedRecipe.Title}");
                }
            }
            else
            {
                Log("Please select a recipe tile first!");
            }
        }
    }
}

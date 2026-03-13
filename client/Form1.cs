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

        private List<Recipe> recipes;
        private List<Recipe> heartedRecipes = new List<Recipe>();

        private Button currentlySelectedRecipe = null;

        private RSA UserRsa;
        private string PublicRsaKey;

        private string TTPPublicKeyBase64 = "";

        string encryptedIDBase64;

        private string username;

        private string certificateBase64;

        private byte[] sessionKeyAes;
        private byte[] sessionIvAes;

        public Form1()
        {
            InitializeComponent();

            Task.Run(() => StartListener(Config.TtpPort, "TTP"));
            Task.Run(() => StartListener(Config.ServerPort, "Server"));
        }

        /// <summary>
        /// listeners for messages from server/ttp
        /// </summary>
        /// <param name="port"></param>
        /// <param name="sender"></param>
        /// <returns></returns>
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
                        using MemoryStream ms = new MemoryStream();
                        byte[] buffer = new byte[8192];
                        int bytesRead;

                        while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            ms.Write(buffer, 0, bytesRead);
                        }

                        if (ms.Length > 0)
                        {
                            string receivedJson = Encoding.UTF8.GetString(ms.ToArray());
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
                                    var ses = JsonSerializer.Deserialize<SessionKeyDistribution>(receivedJson);
                                    
                                    sessionKeyAes = DecryptAesKey(ses.EncryptedAesKey);
                                    sessionIvAes = Convert.FromBase64String(ses.AesIv);

                                    /// recipes list request
                                    var recipesRequest = new RecipesRequest();
                                    string jsonToSend3 = JsonSerializer.Serialize(recipesRequest);
                                    NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend3);

                                    break;

                                case "RecipesResponse":
                                    var res3 = JsonSerializer.Deserialize<RecipesResponse>(receivedJson);

                                    string decryptedRecipesList = DecryptStringWithAes(res3.EncryptedRecipesList, sessionKeyAes, sessionIvAes);

                                    recipes = JsonSerializer.Deserialize<List<Recipe>>(decryptedRecipesList);
                                    
                                    foreach(Recipe r in recipes) {
                                        r.RestoreImageFromString();
                                    }

                                    GenerateRecipeTiles(recipes);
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

        /// <summary>
        /// generating and encrypting client ID
        /// </summary>
        public void GenerateAndEncryptID()
        {
            if (string.IsNullOrEmpty(TTPPublicKeyBase64))
            {
                Log("Error: TTP Public Key not available yet.");
                return;
            }

            try
            {
                /// generating ID using SHA256
                string rawIdSource = Environment.MachineName + username;
                byte[] hashBytes;
                using (SHA256 sha256 = SHA256.Create())
                {
                    hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawIdSource));
                }
                string clientID = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                Log($"Generated Secure ID: {clientID}");

                /// setting up rsa with ttp's public key
                using (RSA ttpRsa = RSA.Create())
                {
                    ttpRsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(TTPPublicKeyBase64), out _);

                    /// encrypting ID with ttp public key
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

        /// <summary>
        /// generating RSA key pair
        /// </summary>
        public void GenerateRSAKeys()
        {
            try
            {
                /// 4096-bit 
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

        /// <summary>
        /// indicator of chosen page (liked/all recipes)
        /// </summary>
        /// <param name="btn"></param>
        private void MoveIndicator(Control btn)
        {
            navPanel.Top = btn.Top;

        }

        private void AllRecipesBtn_Click(object sender, MouseEventArgs e)
        {
            GenerateRecipeTiles(recipes);
            MoveIndicator((Control)sender);
        }

        private void LikedRecipesBtn_Click(object sender, MouseEventArgs e)
        {
            GenerateRecipeTiles(heartedRecipes);
            MoveIndicator((Control)sender);
        }

        /// <summary>
        /// starts the registration to the ttp
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        /// <summary>
        /// updating padlock icon ( if authenticated successfully)
        /// </summary>
        /// <param name="isAuthenticated"></param>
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

        /// <summary>
        /// logging in the application main window
        /// </summary>
        /// <param name="message"></param>
        private void Log(string message)
        {
            if (LogBox.InvokeRequired)
            {
                LogBox.Invoke(new Action(() => Log(message)));
                return;
            }

            LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        /// <summary>
        /// handles the recipe request
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ServiceRequestBtn_Click(object sender, EventArgs e)
        {
            var serviceRequest = new ServiceRequest(encryptedIDBase64, "Recipes");
            string jsonToSend = JsonSerializer.Serialize(serviceRequest);

            /// initiaing service request
            NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend);

        }


        /// <summary>
        /// function converting sixlabors.imagesharp into memory stream
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        public static MemoryStream ToStream(SixLabors.ImageSharp.Image image)
        {
                var memoryStream = new MemoryStream();

                image.Save(memoryStream, new JpegEncoder());

                memoryStream.Position = 0;

                return memoryStream;
        }

        /// <summary>
        /// function that converts the received list of recipes from server into tiles that can be displayed in the UI
        /// </summary>
        /// <param name="recipes"></param>
        private void GenerateRecipeTiles(List<Recipe> recipes)
        {

            if (flowLayoutPanel1.InvokeRequired)
            {
                flowLayoutPanel1.Invoke(new Action<List<Recipe>>(GenerateRecipeTiles), recipes);
                return;
            }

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

        /// <summary>
        /// handles selecting the recipe
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Recipe_Click(object sender, EventArgs e)
        {
            Button clickedTile = sender as Button;

            if (clickedTile != null && clickedTile.Tag is Recipe clickedRecipe)
            {
                currentlySelectedRecipe = clickedTile;
            }
        }

        /// <summary>
        /// handles liking selected recipe
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
                    navPanel.Top = LikedRecipesBtn.Top;
                    Log($"Unhearted: {selectedRecipe.Title}");
                }
            }
            else
            {
                Log("Please select a recipe tile first!");
            }
        }

        /// <summary>
        /// function for decrypting the aes key, returns decrypted bytes
        /// </summary>
        /// <param name="encryptedKeyBase64"></param>
        /// <returns></returns>
        public byte[] DecryptAesKey(string encryptedKeyBase64)
        {
            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedKeyBase64);

                byte[] decryptedBytes = UserRsa.Decrypt(encryptedBytes, RSAEncryptionPadding.OaepSHA256);

                Log("Successfully decrypted AES Session Key");
                return decryptedBytes;
            }
            catch (Exception ex)
            {
                Log($"[ERROR] General error during decryption: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// function decrypting string using AES (client)
        /// </summary>
        /// <param name="cipherTextBase64"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public string DecryptStringWithAes(string cipherTextBase64, byte[] key, byte[] iv)
        {
            try
            {
                byte[] cipherBytes = Convert.FromBase64String(cipherTextBase64);
                string plaintext = null;

                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = key;
                    aesAlg.IV = iv;

                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    using (MemoryStream msDecrypt = new MemoryStream(cipherBytes))
                    {
                        using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                            {
                                plaintext = srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
                return plaintext;
            }
            catch (Exception ex)
            {
                Log($"[ERROR] General error: {ex}");
            }
            return null;
        }
    }
}

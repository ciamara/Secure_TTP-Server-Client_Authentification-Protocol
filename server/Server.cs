using SCS_Shared;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Drawing;

using SCS_client;

namespace server
{
    public class Server
    {
        private RSA ServerRsa;
        private string PublicRsaKey;

        private List<Recipe> recipes = new List<Recipe>();


        private string TTPPublicKeyBase64 = "";

        string encryptedIDBase64;

        private string certificateBase64;

        public Server()
        {
            GenerateRecipes();
        }

        public void GenerateRecipes()
        {

            Recipe newRecipe = new Recipe("Cinnamon Rolls", "4h", false, Image.FromFile("../../../images/crolls.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Sweet & Sour Chicken", "40min", false, Image.FromFile("../../../images/sweetnsour.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Pizza", "1.5h", false, Image.FromFile("../../../images/pizza.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Tiramisu", "40min", false, Image.FromFile("../../../images/tiramisu.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Carbonara", "30min", false, Image.FromFile("../../../images/carbonara.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Butter Chicken", "1h", false, Image.FromFile("../../../images/butterchicken.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Chocolate Chip Cookies", "30min", false, Image.FromFile("../../../images/chocochip.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Baked Potatos", "30min", false, Image.FromFile("../../../images/bakedpotatos.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Pitas", "50min", false, Image.FromFile("../../../images/pitas.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Crepes Suzette", "30min", false, Image.FromFile("../../../images/crepes.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Raspberry Brownies", "40min", false, Image.FromFile("../../../images/brownies.jpg"));
            recipes.Add(newRecipe);

            newRecipe = new Recipe("Apple Pie", "50min", false, Image.FromFile("../../../images/pie.jpg"));
            recipes.Add(newRecipe);


        }

        public async Task StartAsync()
        {
            await StartListener(Config.ServerPort);
        }

        async Task StartListener(int port)
        {
            try
            {
                Log($"Starting Server...");
                TcpListener listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                Log($"Server listening at port {port}");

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
                            Log($"Received: {baseMsg.MessageType} at port {port}");

                            switch (baseMsg.MessageType)
                            {
                                case "TtpPublicKeyResponse":
                                    var res1 = JsonSerializer.Deserialize<TtpPublicKeyResponse>(receivedJson);
                                    TTPPublicKeyBase64 = res1.TtpPublicKey;

                                    GenerateAndEncryptID();
                                    GenerateRSAKeys();

                                    var registrationRequest = new RegistrationRequest(EncryptedId: encryptedIDBase64, PublicKey: PublicRsaKey, sender: "server");
                                    string jsonToSend = JsonSerializer.Serialize(registrationRequest);
                                    await NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, jsonToSend);

                                    break;

                                case "RegistrationResponse":
                                    var res2 = JsonSerializer.Deserialize<RegistrationResponse>(receivedJson);
                                    certificateBase64 = res2.Certificate;
                                    break;

                                case "ServiceRequest":
                                    var req1 = JsonSerializer.Deserialize<ServiceRequest>(receivedJson);
                                    var encryptedClientId = req1.EncryptedClientId;
                                    var requestedService = req1.RequestedService;

                                    switch (requestedService)
                                    {
                                        case "Recipes":
                                            var serverAuthRequest = new ServerAuthRequest(encryptedIDBase64, certificateBase64, encryptedClientId);
                                            string jsonToSend2 = JsonSerializer.Serialize(serverAuthRequest);
                                            await NetworkHelper.SendMessageAsync(Config.TtpIP, Config.TtpPort, jsonToSend2);
                                            break;
                                        default:
                                            Log($"[ERROR] Unknown Request \"{requestedService}\"");
                                            break;
                                    }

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
                Log($"Error listener failed at port {port}: {ex.Message}");
            }
        }

        // generating and encrypting server ID
        void GenerateAndEncryptID()
        {
            if (string.IsNullOrEmpty(TTPPublicKeyBase64))
            {
                Log("Error: TTP Public Key not available yet.");
                return;
            }

            try
            {
                // generating ID using SHA256
                string rawIdSource = Environment.MachineName + "RecipeServer";
                byte[] hashBytes;
                using (SHA256 sha256 = SHA256.Create())
                {
                    hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawIdSource));
                }
                string serverID = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                Log($"Generated Secure ID: {serverID}");

                // setting up rsa with ttp's public key
                using (RSA ttpRsa = RSA.Create())
                {
                    ttpRsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(TTPPublicKeyBase64), out _);

                    // encrypting ID with ttp public key
                    byte[] idBytes = Encoding.UTF8.GetBytes(serverID);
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
        void GenerateRSAKeys()
        {
            try
            {
                // 4096-bit 
                ServerRsa = RSA.Create(4096);

                byte[] publicKeyBytes = ServerRsa.ExportSubjectPublicKeyInfo();
                PublicRsaKey = Convert.ToBase64String(publicKeyBytes);

                Log("Generated RSA 4096-bit key pair.");
            }
            catch (Exception ex)
            {
                Log($"Error generating RSA keys: {ex.Message}");
            }
        }

        // logging with date & time
        void Log(string message)
        {
            Console.WriteLine($"[{DateTime.Now}] {message}.");
        }
    }
}
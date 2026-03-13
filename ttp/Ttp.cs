using SCS_Shared;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;

namespace ttp
{
    public class Ttp
    {
        private RSA TTPRsa;
        private string TTPPublicKeyBase64;

        private string encryptedIDclientBase64;
        private string encryptedIDserverBase64;

        private string decryptedIDclientBase64;
        private string decryptedIDserverBase64;

        private string publicRsaClient;
        private string publicRsaServer;

        public Ttp()
        {
            
        }

        public async Task StartAsync()
        {
            await StartListener(Config.TtpPort);
        }

        /// <summary>
        /// listener to receive messages from server and client
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        async Task StartListener(int port)
        {
            try
            {
                Log($"Starting TTP...");
                TcpListener listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                Log($"TTP listening at port {port}");

                while (true)
                {
                    using (TcpClient client = await listener.AcceptTcpClientAsync())
                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] buffer = new byte[4096];
                        int receivedBytes = await stream.ReadAsync(buffer, 0, buffer.Length);

                        if (receivedBytes > 0)
                        {
                            string receivedJson = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                            var baseMsg = JsonSerializer.Deserialize<BaseMessage>(receivedJson);

                            Log($"Received: {baseMsg} at port {port}");

                            switch (baseMsg.MessageType)
                            {
                                /// client initiated login
                                case "TtpPublicKeyRequest":
                                    /// initiate ttp registration
                                    /// generating and sending public key to server and client
                                    GeneratePublicKey();
                                    var ttpPublicKey = new TtpPublicKeyResponse(TtpPublicKey: TTPPublicKeyBase64);
                                    string jsonToSend = JsonSerializer.Serialize(ttpPublicKey);
                                    NetworkHelper.SendMessageAsync(Config.ClientIP, Config.TtpPort, jsonToSend);
                                    NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend);
                                    break;

                                case "RegistrationRequest":
                                    var req = JsonSerializer.Deserialize<RegistrationRequest>(receivedJson);
                                    if (req.sender == "client")
                                    {
                                        encryptedIDclientBase64 = req.EncryptedId;
                                        decryptedIDclientBase64 = DecryptID(encryptedIDclientBase64);

                                        publicRsaClient = req.PublicKey;
                                        byte[] clientCertificate = IssueCertificate(publicRsaClient, decryptedIDclientBase64);
                                        string clientCertificateBase64 = Convert.ToBase64String(clientCertificate);

                                        var registrationResponse = new RegistrationResponse(IsSuccess: true, Certificate: clientCertificateBase64);
                                        string jsonToSend1 = JsonSerializer.Serialize(registrationResponse);
                                        NetworkHelper.SendMessageAsync(Config.ClientIP, Config.TtpPort, jsonToSend1);

                                    }
                                    if (req.sender == "server")
                                    {
                                        encryptedIDserverBase64 = req.EncryptedId;
                                        decryptedIDserverBase64 = DecryptID(encryptedIDserverBase64);

                                        publicRsaServer = req.PublicKey;
                                        byte[] serverCertificate = IssueCertificate(publicRsaServer, decryptedIDserverBase64);
                                        string serverCertificateBase64 = Convert.ToBase64String(serverCertificate);

                                        var registrationResponse = new RegistrationResponse(IsSuccess: true, Certificate: serverCertificateBase64);
                                        string jsonToSend1 = JsonSerializer.Serialize(registrationResponse);
                                        NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend1);
                                    }             
                                    break;
                                case ("ServerAuthRequest"):
                                    var req2 = JsonSerializer.Deserialize<ServerAuthRequest>(receivedJson);
                                    var req2serverCertificate = req2.ServerCertificate;

                                    string decryptedServerId = DecryptID(req2.EncryptedServerId);

                                    if (decryptedServerId == decryptedIDserverBase64)
                                    {
                                        bool serverValid = VerifyCertificate(req2.ServerCertificate, decryptedServerId, publicRsaServer);
                                        if (serverValid) {
                                            Log("Server authorized successfully");
                                            var serverAuthSuccess = new ServerAuthSuccess("Server authorized");
                                            string jsonToSend2 = JsonSerializer.Serialize(serverAuthSuccess);
                                            await NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend2);

                                            var userAuthChallenge = new UserAuthChallenge("Client information needed for authorization");
                                            string jsonToSend3 = JsonSerializer.Serialize(userAuthChallenge);
                                            await NetworkHelper.SendMessageAsync(Config.ClientIP, Config.TtpPort, jsonToSend3);
                                        }
                                    }
                                    else
                                    {
                                        Log("[ERROR] Auth failed, unregistered server or client ID");
                                    }
                                    break;
                                case ("UserAuthResponse"):
                                    var res1 = JsonSerializer.Deserialize<UserAuthResponse>(receivedJson);

                                    string decryptedClientId = DecryptID(res1.EncryptedId);

                                    if (decryptedClientId == decryptedIDclientBase64)
                                    {
                                        bool userValid = VerifyCertificate(res1.EncryptedCert, decryptedClientId, publicRsaClient);
                                        if (userValid)
                                        {
                                            Log("Client authorized successfully");

                                            byte[] aesKey;
                                            byte[] aesIv;

                                            using (Aes aes = Aes.Create())
                                            {
                                                aes.KeySize = 256;
                                                aes.GenerateKey();
                                                aes.GenerateIV();

                                                aesKey = aes.Key;
                                                aesIv = aes.IV;
                                            }

                                            Log("AES-256 Session Key and IV generated.");
                                            string aesIvString = Convert.ToBase64String(aesIv);

                                            /// Sending Encrypted AES Key and IV to Server
                                            string serverEncryptedAesKey = EncryptWithPublicKey(aesKey, publicRsaServer);

                                            var serverSessionKeyMsg = new SessionKeyDistribution(serverEncryptedAesKey, aesIvString, "Handshake Success");
                                            string jsonToSend4 = JsonSerializer.Serialize(serverSessionKeyMsg);
                                            await NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, jsonToSend4);
                                            Log("Session key distributed to Server");


                                            /// Sending Encrypted AES Key and IV to Client
                                            string clientEncryptedAesKey = EncryptWithPublicKey(aesKey, publicRsaClient);

                                            var clientSessionKeyMsg = new SessionKeyDistribution(clientEncryptedAesKey, aesIvString, "Handshake Success");
                                            string jsonToSend5 = JsonSerializer.Serialize(clientSessionKeyMsg);
                                            await NetworkHelper.SendMessageAsync(Config.ClientIP, Config.TtpPort, jsonToSend5);
                                            Log("Session key distributed to Client");

                                        }
                                    }
                                    break;
                                default:
                                    Log($"Unknown MessageType={baseMsg.MessageType}");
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

        /// <summary>
        /// generating rsa keys to send public key to client and server
        /// </summary>
        void GeneratePublicKey()
        {
            try
            {
                /// 4096 bit
                TTPRsa = RSA.Create(4096);

                byte[] publicKeyBytes = TTPRsa.ExportSubjectPublicKeyInfo();

                TTPPublicKeyBase64 = Convert.ToBase64String(publicKeyBytes);

                Log("TTP RSA 4096 keys generated successfully.");
            }
            catch (Exception ex)
            {
                Log($"Error generating TTP keys: {ex.Message}");
            }
        }

        /// <summary>
        /// logging with date 
        /// </summary>
        /// <param name="message"></param>& time
        void Log(string message)
        {
            Console.WriteLine($"[{DateTime.Now}] {message}.");
        }

        public byte[] IssueCertificate(string publicKeyBase64, string ID)
        {
            try
            {
                /// importing rsa key
                using (RSA rsa = RSA.Create())
                {
                    byte[] publicKeyBytes = Convert.FromBase64String(publicKeyBase64);
                    rsa.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);

                    /// creating a certificate request
                   /// Distinguish the certificate using the hashed ID generated earlier 
                    var subjectName = new X500DistinguishedName($"CN={ID}");
                    var request = new CertificateRequest(
                        subjectName,
                        rsa,
                        HashAlgorithmName.SHA256,
                        RSASignaturePadding.Pkcs1);

                    /// signing the certificate using ttp private key 
                    /// + validity period
                    DateTimeOffset start = DateTimeOffset.UtcNow;
                    DateTimeOffset end = start.AddDays(1);

                    /// serial number
                    byte[] serialNumber = new byte[8];
                    RandomNumberGenerator.Fill(serialNumber);

                    using (X509Certificate2 certificate = request.Create(
                        subjectName,
                        X509SignatureGenerator.CreateForRSA(TTPRsa, RSASignaturePadding.Pkcs1),
                        start,
                        end,
                        serialNumber))
                    {
                        Log($"X.509 Certificate issued for ID: {ID}");

                        return certificate.Export(X509ContentType.Cert);
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Failed to issue certificate: {ex.Message}");
                return null;
            }
        }

        public string DecryptID(string encryptedID)
        {
            try
            {
                /// to bytes
                byte[] encryptedBytes = Convert.FromBase64String(encryptedID);

                /// decrypting using ttp's private key
                byte[] decryptedBytes = TTPRsa.Decrypt(encryptedBytes, RSAEncryptionPadding.OaepSHA256);

                /// convert bytes back to the UTF8 string (the hashed ID)
                string decryptedID = Encoding.UTF8.GetString(decryptedBytes);

                Log($"Successfully decrypted ID: {decryptedID}");
                return decryptedID;
            }
            catch (CryptographicException ex)
            {
                Log($"Decryption failed. This usually means the wrong public key was used: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Log($"General error during ID decryption: {ex.Message}");
                return null;
            }
        }

        public bool VerifyCertificate(string certificateBase64, string expectedId, string expectedPublicKeyBase64) {
            try
            {
                byte[] certBytes = Convert.FromBase64String(certificateBase64);
                using (X509Certificate2 cert = new X509Certificate2(certBytes))
                {
                    bool isSubjectValid = cert.Subject == $"CN={expectedId}";

                    using (RSA certRsa = cert.GetRSAPublicKey())
                    {
                        string certPublicKeyBase64 = Convert.ToBase64String(certRsa.ExportSubjectPublicKeyInfo());
                        bool isKeyValid = (certPublicKeyBase64 == expectedPublicKeyBase64);

                        if (isSubjectValid && isKeyValid)
                        {
                            Log($"Success: Certificate for {expectedId} is valid.");
                            return true;
                        }
                        else
                        {
                            Log($"[ERROR] Certificate validation failed for {expectedId}. Subject Match: {isSubjectValid}, Key Match: {isKeyValid}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"[ERROR] Invalid certificate: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// A function for encrypting with ttps public key
        /// </summary>
        /// <param name="dataToEncrypt"></param>
        /// <param name="publicKeyBase64"></param>
        /// <returns></returns>
        public string EncryptWithPublicKey(byte[] dataToEncrypt, string publicKeyBase64)
        {
            try
            {
                using (RSA rsa = RSA.Create())
                {
                    rsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKeyBase64), out _);
                    byte[] encryptedData = rsa.Encrypt(dataToEncrypt, RSAEncryptionPadding.OaepSHA256);
                    return Convert.ToBase64String(encryptedData);
                }
            }
            catch (Exception ex)
            {
                Log($"[ERROR] Encryption with public key failed: {ex.Message}");
                return null;
            }
        }
    }
}
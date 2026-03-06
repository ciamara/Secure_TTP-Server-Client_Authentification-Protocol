using SCS_Shared;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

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

        // listener to receive messages from server and client
        async Task StartListener(int port)
        {
            try
            {
                Console.WriteLine($"Starting TTP...");
                TcpListener listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                Console.WriteLine($"TTP listening at port {port}");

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
                            Log($"Received: {receivedMessage} at port {port}");

                            switch (receivedMessage)
                            {
                                // client initiated login
                                case "start_registration":
                                    // initiate ttp registration
                                    // generating and sending public key to server and client
                                    GeneratePublicKey();
                                    NetworkHelper.SendMessageAsync(Config.ClientIP, Config.TtpPort, TTPPublicKeyBase64);
                                    NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, TTPPublicKeyBase64);
                                    break;

                                case "encryptedIDclient":
                                    encryptedIDclientBase64 = receivedMessage;
                                    decryptedIDclientBase64 = DecryptID(encryptedIDclientBase64);
                                    break;

                                case "encryptedIDserver":
                                    encryptedIDserverBase64 = receivedMessage;
                                    decryptedIDserverBase64 = DecryptID(encryptedIDserverBase64);
                                    break;

                                case "publicRsaKeyServer":
                                    publicRsaServer = receivedMessage;
                                    byte[] serverCertificate = IssueCertificate(publicRsaServer, decryptedIDserverBase64);
                                    string serverCertificateBase64 = Convert.ToBase64String(serverCertificate);
                                    NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, serverCertificateBase64);
                                    break;

                                case "publicRsaKeyClient":
                                    publicRsaClient = receivedMessage;
                                    byte[] clientCertificate = IssueCertificate(publicRsaClient, decryptedIDclientBase64);
                                    string clientCertificateBase64 = Convert.ToBase64String(clientCertificate);
                                    NetworkHelper.SendMessageAsync(Config.ClientIP, Config.TtpPort, clientCertificateBase64);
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

        // generating rsa keys to send public key to client and server
        void GeneratePublicKey()
        {
            try
            {
                // 4096 bit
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

        // logging with date & time
        void Log(string message)
        {
            Console.WriteLine($"[{DateTime.Now}] {message}.");
        }

        public byte[] IssueCertificate(string publicKeyBase64, string ID)
        {
            try
            {
                // importing rsa key
                using (RSA rsa = RSA.Create())
                {
                    byte[] publicKeyBytes = Convert.FromBase64String(publicKeyBase64);
                    rsa.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);

                    // creating a certificate request
                   // Distinguish the certificate using the hashed ID generated earlier 
                    var subjectName = new X500DistinguishedName($"CN={ID}");
                    var request = new CertificateRequest(
                        subjectName,
                        rsa,
                        HashAlgorithmName.SHA256,
                        RSASignaturePadding.Pkcs1);

                    // signing the certificate using ttp private key 
                    // + validity period
                    DateTimeOffset start = DateTimeOffset.UtcNow;
                    DateTimeOffset end = start.AddDays(1);

                    // serial number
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
                // to bytes
                byte[] encryptedBytes = Convert.FromBase64String(encryptedID);

                // decrypting using ttp's private key
                byte[] decryptedBytes = TTPRsa.Decrypt(encryptedBytes, RSAEncryptionPadding.OaepSHA256);

                // 3. Convert bytes back to the UTF8 string (the hashed ID)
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
    }
}
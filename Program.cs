using System.Net;
using System.Net.Sockets;
using System.Text;

string clientIP = "10.0.2.2";
string ttpIP    = "10.0.2.10";
string serverIP = "10.0.2.20";

int ttpPort = 5000;
int serverPort = 6000;

 //test
_ = StartListener(ttpPort);

Console.WriteLine("Test communication...");
int counter = 1;

while (true)
{
    await Task.Delay(3000);

    string msg = $"Test message number: {counter}";
    await SendMessage(serverIP, serverPort, msg);

    counter++;
}
//test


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
                    Console.WriteLine($"Received: {receivedMessage} at port {port}");
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error listener failed at port {port}: {ex.Message}");
    }
}

async Task SendMessage(string ip, int port, string message)
{
    try
    {
        using (TcpClient client = new TcpClient())
        {
            await client.ConnectAsync(ip, port);
            using (NetworkStream stream = client.GetStream())
            {
                byte[] dataToSend = Encoding.UTF8.GetBytes(message);
                await stream.WriteAsync(dataToSend, 0, dataToSend.Length);

                Console.WriteLine($"Sent: '{message}'");
            }
        }
    }
    catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionRefused)
    {
        Console.WriteLine($"Waiting for {ip}:{port} to connect...");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error can't connect with {ip}:{port} - {ex.Message}");
    }
}

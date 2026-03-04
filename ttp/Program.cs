using System.Net;
using System.Net.Sockets;
using System.Text;
using SCS_Shared;

// Test
_ = StartListener(Config.TtpPort);

while (true)
{
    await Task.Delay(3000);
    await NetworkHelper.SendMessageAsync(Config.ServerIP, Config.ServerPort, "Hello server :3");
}
// Test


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

                    // Here we will add what to do with the received message
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error listener failed at port {port}: {ex.Message}");
    }
}
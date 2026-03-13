using System.Net.Sockets;
using System.Text;

namespace SCS_Shared;

public static class NetworkHelper
{
    /// <summary>
    /// shared function for sending messages between client/server/ttp
    /// </summary>
    /// <param name="ip"></param>
    /// <param name="port"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    public static async Task SendMessageAsync(string ip, int port, string message)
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
                    Log($"Sent to {ip}:{port} - '{message}'");
                }
            }
        }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionRefused)
        {
            Log($"Waiting for {ip}:{port} to connect...");
        }
        catch (Exception ex)
        {
            Log($"Error can't connect with {ip}:{port} - {ex.Message}");
        }
    }

    /// <summary>
    /// logging with date 
    /// </summary>
    /// <param name="message"></param>& time
    private static void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now}] {message}.");
    }
}

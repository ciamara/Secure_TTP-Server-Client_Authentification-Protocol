using System.Net;
using System.Net.Sockets;
using System.Text;

int listenerPort = 5000;

Console.WriteLine($"Starting TTP...");
TcpListener listener = new TcpListener(IPAddress.Any, listenerPort);

listener.Start();
Console.WriteLine($"TTP listening at port {listenerPort}");


TcpClient client = await listener.AcceptTcpClientAsync();
Console.WriteLine("Client connected");

NetworkStream stream = client.GetStream();

byte[] buffer = new byte[1024];
int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

Console.WriteLine($"Otrzymano wiadomość: {message}");

client.Close();
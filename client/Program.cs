using contract;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

TcpClient client = new TcpClient();

await client.ConnectAsync("127.0.0.1", 5000);

Console.WriteLine("Connected to server.");

NetworkStream stream = client.GetStream();

Console.WriteLine("Username: ");
string username = Console.ReadLine()!;

_ = Task.Run(async () =>
{
    byte[] buffer = new byte[1024];

    while (true)
    {
        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

        if (bytesRead == 0)
            break;

        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        Console.WriteLine(response);
    }
});

while (true)
{
    string? message = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(message))
        continue;

    ChatPacket packet = new()
    {
        Type = "MESSAGE",
        Username = username,
        Content = message
    };

    string json = JsonSerializer.Serialize(packet) + "\n";

    byte[] data = Encoding.UTF8.GetBytes(json);

    await stream.WriteAsync(data, 0, data.Length);
}
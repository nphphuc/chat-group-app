using contract;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

TcpListener server = new TcpListener(IPAddress.Any, 5000);

List<TcpClient> clients = new();

server.Start();

Console.WriteLine("Server started on port 5000. Waiting for clients...");

while (true)
{
    TcpClient client = await server.AcceptTcpClientAsync();

    clients.Add(client);

    Console.WriteLine("Client connected.");

    _ = HandleClientAsync(client);
}

async Task HandleClientAsync(TcpClient client)
{
    try
    {
        NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[1024];

        StringBuilder messageBuffer = new();

        while (true)
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

            if (bytesRead == 0)
            {
                Console.WriteLine("Client disconnected.");
                clients.Remove(client);
                break;
            }

            string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            messageBuffer.Append(chunk);

            while (messageBuffer.ToString().Contains('\n'))
            {
                string fullBuffer = messageBuffer.ToString();

                int newlineIndex = fullBuffer.IndexOf('\n');

                string json = fullBuffer[..newlineIndex];

                messageBuffer.Remove(0, newlineIndex + 1);

                ChatPacket? packet =
                    JsonSerializer.Deserialize<ChatPacket>(json);

                if (packet == null)
                    continue;

                Console.WriteLine(
                    $"[{packet.Username}]: {packet.Content}");

                string outgoing =
                    $"[{packet.Username}]: {packet.Content}\n";

                byte[] data = Encoding.UTF8.GetBytes(outgoing);

                foreach (TcpClient otherClient in clients)
                {
                    if (otherClient == client)
                        continue;

                    NetworkStream otherStream =
                        otherClient.GetStream();

                    await otherStream.WriteAsync(
                        data,
                        0,
                        data.Length);
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    finally
    {
        clients.Remove(client);
        client.Close();
    }
}


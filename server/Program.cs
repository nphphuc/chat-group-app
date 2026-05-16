using contract;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

TcpListener server = new TcpListener(IPAddress.Any, 5000);

//List<TcpClient> clients = new();
List<ClientSession> sessions = new();

server.Start();

Console.WriteLine("Server started on port 5000. Waiting for clients...");

while (true)
{
    TcpClient client = await server.AcceptTcpClientAsync();

    //clients.Add(client);

    Console.WriteLine("Client connected.");

    _ = HandleClientAsync(client);
}

async Task HandleClientAsync(TcpClient client)
{
    ClientSession? session = null;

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
                //Console.WriteLine("Client disconnected.");
                //clients.Remove(client);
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

                // login
                if (packet.Type == "LOGIN")
                {
                    session = new ClientSession
                    {
                        Username = packet.Username,
                        Client = client
                    };
                    sessions.Add(session);
                    Console.WriteLine($"[{session.Username}] logged in.");
                    continue;
                }

                // message
                if (packet.Type == "MESSAGE")
                {
                    if (session == null)
                        continue;

                    ClientSession? target =
                        sessions.FirstOrDefault(
                            x => x.Username == packet.To);

                    if (target == null)
                        continue;

                    string outgoing =
                        $"[{session.Username}]: {packet.Content}\n";

                    byte[] data =
                        Encoding.UTF8.GetBytes(outgoing);

                    NetworkStream targetStream =
                        target.Client.GetStream();

                    await targetStream.WriteAsync(
                        data,
                        0,
                        data.Length);

                    Console.WriteLine(
                        $"{session.Username} -> {target.Username}: {packet.Content}");
                }

                //Console.WriteLine(
                //    $"[{packet.Username}]: {packet.Content}");

                //string outgoing =
                //    $"[{packet.Username}]: {packet.Content}\n";

                //byte[] data = Encoding.UTF8.GetBytes(outgoing);

                //foreach (TcpClient otherClient in clients)
                //{
                //    if (otherClient == client)
                //        continue;

                //    NetworkStream otherStream =
                //        otherClient.GetStream();

                //    await otherStream.WriteAsync(
                //        data,
                //        0,
                //        data.Length);
                //}
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    finally
    {
        if (session != null)
        {
            sessions.Remove(session);
            Console.WriteLine($"[{session.Username}] disconnected.");
        }
        //clients.Remove(client);
        client.Close();
    }
}


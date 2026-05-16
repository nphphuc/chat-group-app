using contract;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

//TcpClient? client = null;
//NetworkStream? stream = null;
//string? username = null;

//while (true)
//{
//    try
//    {
//        client = new TcpClient();

//        Console.WriteLine("Connecting to server...");

//        await client.ConnectAsync("127.0.0.1", 5000);

//        Console.WriteLine("Connected.");

//        stream = client.GetStream();

//        Console.Write("Username: ");

//        username = Console.ReadLine()!;

//        break;
//    }
//    catch
//    {
//        Console.WriteLine("Server offline. Retrying in 3 seconds...");

//        await Task.Delay(3000);
//    }
//}

//if (stream is null)
//{
//    Console.WriteLine("Stream initialization failed.");
//    return;
//}

////TcpClient client = new TcpClient();

////await client.ConnectAsync("127.0.0.1", 5000);

////Console.WriteLine("Connected to server.");

////NetworkStream stream = client.GetStream();

////Console.WriteLine("Username: ");
////string username = Console.ReadLine()!;

//// login packet
//ChatPacket loginPacket = new()
//{
//    Type = "LOGIN",
//    Username = username,
//};

//string loginJson = JsonSerializer.Serialize(loginPacket) + "\n";

//byte[] loginData = Encoding.UTF8.GetBytes(loginJson);
//try
//{
//    await stream.WriteAsync(loginData, 0, loginData.Length);
//} catch
//{
//    Console.WriteLine("Failed to send login packet. Server might be offline.");
//}


//// receive loop
//_ = Task.Run(async () =>
//{
//    try
//    {
//        byte[] buffer = new byte[1024];

//        while (true)
//        {
//            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

//            if (bytesRead == 0)
//            {
//                Console.WriteLine("Disconnected from server.");
//                break;
//            }                

//            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

//            Console.WriteLine(response);
//        }
//    }
//    catch
//    {
//        Console.WriteLine("Disconnected from server.");
//    }
//});

//while (true)
//{
//    //string? message = Console.ReadLine();

//    //if (string.IsNullOrWhiteSpace(message))
//    //    continue;
//    Console.Write("To: ");
//    string to = Console.ReadLine()!;

//    Console.Write("Message: ");
//    string content = Console.ReadLine()!;

//    ChatPacket packet = new()
//    {
//        Type = "MESSAGE",
//        To = to,
//        Content = content
//    };

//    string json = JsonSerializer.Serialize(packet) + "\n";

//    byte[] data = Encoding.UTF8.GetBytes(json);
//    try
//    {
//        await stream.WriteAsync(data, 0, data.Length);
//    }
//    catch
//    {
//        Console.WriteLine("Disconnected from server.");
//    }
//}

Console.Write("Username: ");
string username = Console.ReadLine()!;

while (true)
{
    TcpClient? client = null;
    NetworkStream? stream = null;

    try
    {
        client = new TcpClient();

        Console.WriteLine("Connecting to server...");

        await client.ConnectAsync("127.0.0.1", 5000);

        Console.WriteLine("Connected.");

        stream = client.GetStream();

        // LOGIN
        ChatPacket loginPacket = new()
        {
            Type = "LOGIN",
            Username = username
        };

        string loginJson =
            JsonSerializer.Serialize(loginPacket) + "\n";

        byte[] loginData =
            Encoding.UTF8.GetBytes(loginJson);

        await stream.WriteAsync(
            loginData,
            0,
            loginData.Length);

        // RECEIVE LOOP
        _ = Task.Run(async () =>
        {
            try
            {
                byte[] buffer = new byte[1024];

                while (true)
                {
                    int bytesRead =
                        await stream.ReadAsync(
                            buffer,
                            0,
                            buffer.Length);

                    if (bytesRead == 0)
                        throw new Exception();

                    string response =
                        Encoding.UTF8.GetString(
                            buffer,
                            0,
                            bytesRead);

                    Console.WriteLine($"\n{response}");
                }
            }
            catch
            {
                Console.WriteLine(
                    "\nLost connection to server.");
            }
        });

        // SEND LOOP
        while (true)
        {
            Console.Write("To: ");
            string to = Console.ReadLine()!;

            Console.Write("Message: ");
            string content = Console.ReadLine()!;

            ChatPacket packet = new()
            {
                Type = "MESSAGE",
                To = to,
                Content = content
            };

            string json =
                JsonSerializer.Serialize(packet) + "\n";

            byte[] data =
                Encoding.UTF8.GetBytes(json);

            await stream.WriteAsync(
                data,
                0,
                data.Length);
        }
    }
    catch
    {
        Console.WriteLine(
            "Disconnected from server.");
    }
    finally
    {
        stream?.Close();
        client?.Close();
    }

    Console.WriteLine(
        "Retrying in 3 seconds...");

    await Task.Delay(3000);
}
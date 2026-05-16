using System.Net.Sockets;

namespace contract
{
    public class ClientSession
    {
        public TcpClient Client { get; set; } = null!;
        public string Username { get; set; } = "";
    }
}

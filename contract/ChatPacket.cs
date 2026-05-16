namespace contract
{
    public class ChatPacket
    {
        public string Type { get; set; } = "";
        public string? To { get; set; }
        public string? Username { get; set; }
        public string? Content { get; set; }
    }
}

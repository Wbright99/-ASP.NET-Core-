namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 聊天消息表
    /// </summary>
    public class ChatMessage
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string MessageType { get; set; } = "text";
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User Sender { get; set; } = null!;
        public User Receiver { get; set; } = null!;
    }
}

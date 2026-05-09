namespace SmartCommunity.Core.DTOs
{
    public class ChatMessageDto
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public string? SenderName { get; set; }
        public int ReceiverId { get; set; }
        public string? ReceiverName { get; set; }
        public string Content { get; set; } = string.Empty;
        public string MessageType { get; set; } = "text";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChatSendDto
    {
        public int ReceiverId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string MessageType { get; set; } = "text";
    }

    public class ConversationDto
    {
        public int ContactId { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string? ContactAvatar { get; set; }
        public int ContactRole { get; set; }
        public string? LastMessage { get; set; }
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
    }

    public class ContactDto
    {
        public int Id { get; set; }
        public string RealName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Avatar { get; set; }
        public int Role { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
}

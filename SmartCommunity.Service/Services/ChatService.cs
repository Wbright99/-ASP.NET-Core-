using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class ChatService : IChatService
    {
        private readonly IUnitOfWork _uow;

        public ChatService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ApiResponse<ChatMessageDto>> SendMessageAsync(int senderId, ChatSendDto dto)
        {
            var sender = await _uow.Users.GetByIdAsync(senderId);
            var receiver = await _uow.Users.GetByIdAsync(dto.ReceiverId);

            if (sender == null || receiver == null)
                return ApiResponse<ChatMessageDto>.Fail("用户不存在");

            var message = new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = dto.ReceiverId,
                Content = dto.Content,
                MessageType = dto.MessageType,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            await _uow.ChatMessages.AddAsync(message);
            await _uow.SaveChangesAsync();

            return ApiResponse<ChatMessageDto>.Success(new ChatMessageDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                SenderName = sender.RealName,
                ReceiverId = message.ReceiverId,
                ReceiverName = receiver.RealName,
                Content = message.Content,
                MessageType = message.MessageType,
                IsRead = message.IsRead,
                CreatedAt = message.CreatedAt
            }, "发送成功");
        }

        public async Task<ApiResponse<List<ChatMessageDto>>> GetMessagesAsync(int userId, int contactId, int page = 1, int pageSize = 50)
        {
            // 标记对方发来的消息为已读
            var unreadMessages = await _uow.ChatMessages.FindAsync(
                m => m.SenderId == contactId && m.ReceiverId == userId && !m.IsRead);
            foreach (var msg in unreadMessages) msg.IsRead = true;
            await _uow.SaveChangesAsync();

            var messages = await _uow.ChatMessages.Query()
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => (m.SenderId == userId && m.ReceiverId == contactId) ||
                             (m.SenderId == contactId && m.ReceiverId == userId))
                .OrderByDescending(m => m.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new ChatMessageDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.RealName,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver.RealName,
                    Content = m.Content,
                    MessageType = m.MessageType,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt
                })
                .ToListAsync();

            messages.Reverse();
            return ApiResponse<List<ChatMessageDto>>.Success(messages);
        }

        public async Task<ApiResponse<List<ConversationDto>>> GetConversationsAsync(int userId)
        {
            var allMessages = await _uow.ChatMessages.Query()
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            var conversations = allMessages
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => new
                {
                    ContactId = g.Key,
                    LastMessage = g.First().Content,
                    LastMessageTime = g.First().CreatedAt,
                    UnreadCount = g.Count(m => m.ReceiverId == userId && !m.IsRead)
                })
                .OrderByDescending(x => x.LastMessageTime)
                .ToList();

            // 批量加载联系人信息，避免N+1查询
            var contactIds = conversations.Select(c => c.ContactId).ToList();
            var contacts = await _uow.Users.FindAsync(u => contactIds.Contains(u.Id));
            var contactMap = contacts.ToDictionary(u => u.Id);

            var result = new List<ConversationDto>();
            foreach (var c in conversations)
            {
                if (contactMap.TryGetValue(c.ContactId, out var contact))
                {
                    result.Add(new ConversationDto
                    {
                        ContactId = contact.Id,
                        ContactName = contact.RealName,
                        ContactAvatar = contact.Avatar,
                        ContactRole = (int)contact.Role,
                        LastMessage = c.LastMessage,
                        LastMessageTime = c.LastMessageTime,
                        UnreadCount = c.UnreadCount
                    });
                }
            }

            return ApiResponse<List<ConversationDto>>.Success(result);
        }

        public async Task<ApiResponse<List<ContactDto>>> GetContactsAsync(int userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null) return ApiResponse<List<ContactDto>>.Fail("用户不存在");

            var contacts = new List<ContactDto>();

            if (user.Role == UserRole.Elderly)
            {
                var familyRelations = await _uow.FamilyRelations.FindAsync(f => f.ElderlyUserId == userId);
                var familyIds = familyRelations.Select(r => r.FamilyUserId).ToList();
                if (familyIds.Any())
                {
                    var families = await _uow.Users.FindAsync(u => familyIds.Contains(u.Id) && u.IsActive);
                    foreach (var f in families) contacts.Add(MapToContact(f, "家属"));
                }
                var admins = await _uow.Users.FindAsync(u => u.Role == UserRole.Admin && u.IsActive);
                foreach (var admin in admins) contacts.Add(MapToContact(admin, "管理员"));
            }
            else if (user.Role == UserRole.Family)
            {
                var relations = await _uow.FamilyRelations.FindAsync(f => f.FamilyUserId == userId);
                var elderlyIds = relations.Select(r => r.ElderlyUserId).ToList();
                if (elderlyIds.Any())
                {
                    var elderlyUsers = await _uow.Users.FindAsync(u => elderlyIds.Contains(u.Id) && u.IsActive);
                    foreach (var e in elderlyUsers) contacts.Add(MapToContact(e, "老人"));
                }
                var admins = await _uow.Users.FindAsync(u => u.Role == UserRole.Admin && u.IsActive);
                foreach (var admin in admins) contacts.Add(MapToContact(admin, "管理员"));
            }
            else if (user.Role == UserRole.Worker)
            {
                var orderUserIds = (await _uow.Orders.FindAsync(o => o.WorkerId == userId))
                    .Select(o => o.UserId).Distinct().ToList();
                // Also include booked-by users (family who booked for elderly)
                var bookedByIds = (await _uow.Orders.FindAsync(o => o.WorkerId == userId && o.BookedBy != null))
                    .Select(o => o.BookedBy!.Value).Distinct().ToList();
                var allContactIds = orderUserIds.Union(bookedByIds).ToList();
                if (allContactIds.Any())
                {
                    var orderUsers = await _uow.Users.FindAsync(u => allContactIds.Contains(u.Id) && u.IsActive);
                    foreach (var u in orderUsers)
                    {
                        var roleName = u.Role switch
                        {
                            UserRole.Elderly => "老人",
                            UserRole.Family => "家属",
                            _ => "客户"
                        };
                        contacts.Add(MapToContact(u, roleName));
                    }
                }
                var admins = await _uow.Users.FindAsync(u => u.Role == UserRole.Admin && u.IsActive);
                foreach (var admin in admins) contacts.Add(MapToContact(admin, "管理员"));
            }
            else if (user.Role == UserRole.Admin)
            {
                var allUsers = await _uow.Users.FindAsync(u => u.Id != userId && u.IsActive);
                foreach (var u in allUsers)
                {
                    var roleName = u.Role switch
                    {
                        UserRole.Elderly => "老人",
                        UserRole.Family => "家属",
                        UserRole.Worker => "服务人员",
                        _ => "用户"
                    };
                    contacts.Add(MapToContact(u, roleName));
                }
            }

            return ApiResponse<List<ContactDto>>.Success(contacts);
        }

        public async Task<ApiResponse<object>> MarkAsReadAsync(int userId, int contactId)
        {
            var messages = await _uow.ChatMessages.FindAsync(
                m => m.SenderId == contactId && m.ReceiverId == userId && !m.IsRead);

            foreach (var msg in messages) msg.IsRead = true;
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok("已读");
        }

        public async Task<ApiResponse<int>> GetUnreadCountAsync(int userId)
        {
            var count = await _uow.ChatMessages.CountAsync(m => m.ReceiverId == userId && !m.IsRead);
            return ApiResponse<int>.Success(count);
        }

        private static ContactDto MapToContact(User user, string roleName) => new()
        {
            Id = user.Id,
            RealName = user.RealName,
            Phone = user.Phone,
            Avatar = user.Avatar,
            Role = (int)user.Role,
            RoleName = roleName
        };
    }
}

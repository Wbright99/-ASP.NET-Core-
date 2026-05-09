using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService) => _chatService = chatService;

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        /// <summary>
        /// 发送消息
        /// </summary>
        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] ChatSendDto dto)
        {
            var result = await _chatService.SendMessageAsync(GetUserId(), dto);
            return Ok(result);
        }

        /// <summary>
        /// 获取与某人的聊天记录
        /// </summary>
        [HttpGet("messages/{contactId}")]
        public async Task<IActionResult> GetMessages(int contactId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            var result = await _chatService.GetMessagesAsync(GetUserId(), contactId, page, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// 获取会话列表
        /// </summary>
        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations()
        {
            var result = await _chatService.GetConversationsAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 获取可聊天的联系人列表
        /// </summary>
        [HttpGet("contacts")]
        public async Task<IActionResult> GetContacts()
        {
            var result = await _chatService.GetContactsAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 标记某人消息已读
        /// </summary>
        [HttpPost("read/{contactId}")]
        public async Task<IActionResult> MarkAsRead(int contactId)
        {
            var result = await _chatService.MarkAsReadAsync(GetUserId(), contactId);
            return Ok(result);
        }

        /// <summary>
        /// 获取未读消息总数
        /// </summary>
        [HttpGet("unread")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var result = await _chatService.GetUnreadCountAsync(GetUserId());
            return Ok(result);
        }
    }
}

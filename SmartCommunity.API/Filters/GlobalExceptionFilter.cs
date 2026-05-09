using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SmartCommunity.Core.DTOs;

namespace SmartCommunity.API.Filters
{
    /// <summary>
    /// 全局异常过滤器
    /// </summary>
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "未处理异常: {Message}", context.Exception.Message);

            var (message, statusCode) = context.Exception switch
            {
                UnauthorizedAccessException => ("未授权访问", 401),
                KeyNotFoundException => ("资源不存在", 404),
                ArgumentException argEx => (argEx.Message, 400),
                InvalidOperationException => ("操作无效", 400),
                _ => ("服务器内部错误", 500)
            };

            var response = ApiResponse<object>.Fail(message, statusCode);
            context.Result = new ObjectResult(response) { StatusCode = statusCode };
            context.ExceptionHandled = true;
        }
    }
}

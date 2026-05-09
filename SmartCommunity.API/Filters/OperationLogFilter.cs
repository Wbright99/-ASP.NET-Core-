using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Filters;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Filters
{
    /// <summary>
    /// 操作日志过滤器
    /// </summary>
    public class OperationLogFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();
            var resultContext = await next();
            stopwatch.Stop();

            try
            {
                var userId = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var username = context.HttpContext.User.FindFirst(ClaimTypes.Name)?.Value;

                var log = new OperationLog
                {
                    UserId = userId != null ? int.Parse(userId) : null,
                    Username = username,
                    Module = context.ActionDescriptor.RouteValues["controller"],
                    Action = context.ActionDescriptor.RouteValues["action"],
                    Method = context.HttpContext.Request.Method,
                    Url = context.HttpContext.Request.Path,
                    ElapsedMs = stopwatch.ElapsedMilliseconds,
                    Ip = context.HttpContext.Connection.RemoteIpAddress?.ToString(),
                    CreatedAt = DateTime.Now
                };

                var uow = context.HttpContext.RequestServices.GetService<IUnitOfWork>();
                if (uow != null)
                {
                    await uow.OperationLogs.AddAsync(log);
                    await uow.SaveChangesAsync();
                }
            }
            catch
            {
                // 日志记录不应影响业务
            }
        }
    }
}

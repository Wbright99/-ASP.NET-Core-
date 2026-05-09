namespace SmartCommunity.Core.DTOs
{
    /// <summary>
    /// 统一API响应格式
    /// </summary>
    public class ApiResponse<T>
    {
        public int Code { get; set; } = 200;
        public string Msg { get; set; } = "success";
        public T? Data { get; set; }

        public static ApiResponse<T> Success(T data, string msg = "success")
            => new() { Code = 200, Msg = msg, Data = data };

        public static ApiResponse<T> Fail(string msg, int code = 400)
            => new() { Code = code, Msg = msg };

        public static ApiResponse<object> Ok(string msg = "操作成功")
            => new() { Code = 200, Msg = msg };
    }

    /// <summary>
    /// 分页请求
    /// </summary>
    public class PageRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public bool IsDesc { get; set; } = true;
    }

    /// <summary>
    /// 分页响应
    /// </summary>
    public class PageResponse<T>
    {
        public List<T> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
    }
}

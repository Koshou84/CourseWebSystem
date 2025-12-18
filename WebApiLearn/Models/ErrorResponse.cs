using static System.Net.WebRequestMethods;

namespace WebApiLearn.Models
{
    /// <summary>
    /// 統一的錯誤回應格式
    /// Message: 錯誤訊息
    /// Details: 詳細錯誤資訊(僅開發環境)
    /// Timestamp: 錯誤發生時間
    /// Path: 請求路徑
    /// StatusCode: HTTP 狀態碼(預設 500)
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// 錯誤訊息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 錯誤詳細資訊
        /// </summary>
        public string? Details { get; set; }

        /// <summary>
        /// 錯誤發生時間
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 請求路徑
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// HTTP 狀態碼
        /// </summary>
        public int StatusCode { get; set; }

        public ErrorResponse(string message, string path, int statusCode = 500)
        {
            Message = message;
            Path = path;
            StatusCode = statusCode;
            Timestamp = DateTime.Now;
        }
    }
}

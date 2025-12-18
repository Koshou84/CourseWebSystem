using System.Net.Http.Json;
using ConsoleAppClient.Models;

namespace ConsoleAppClient.ApiClients
{
    /// <summary>
    /// 課程相關的 API 呼叫
    /// </summary>
    public class CourseScheduleApiClient
    {
        private readonly HttpClient _httpClient;

        public CourseScheduleApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// 取得所有課程
        /// </summary>
        /// <returns>課程清單</returns>
        public async Task<List<CourseScheduleModel>?> GetCoursesAsync()
        {
            Console.WriteLine($"呼叫 API: GET {_httpClient.BaseAddress}api/CourseSchedule");

            var response = await _httpClient.GetAsync("api/CourseSchedule");

            if (response.IsSuccessStatusCode)
            {
                var courses = await response.Content.ReadFromJsonAsync<List<CourseScheduleModel>>();
                Console.WriteLine($"✓ 成功取得 {courses?.Count ?? 0} 筆課程資料");
                return courses;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"✗ 取得課程失敗! 狀態碼: {response.StatusCode}");
                Console.WriteLine($"錯誤訊息: {errorContent}");
                return null;
            }
        }
    }
}

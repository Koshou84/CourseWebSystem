using System.Net.Http.Json;
using ConsoleAppClient.Models;

namespace ConsoleAppClient.ApiClients
{
    /// <summary>
    /// 商店相關的 API 呼叫
    /// </summary>
    public class ShopApiClient
    {
        private readonly HttpClient _httpClient;

        public ShopApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// 取得所有訂單
        /// </summary>
        /// <returns>訂單清單</returns>
        public async Task<List<ShopOrderModel>?> GetOrdersAsync()
        {
            Console.WriteLine($"呼叫 API: GET {_httpClient.BaseAddress}api/shop");

            var response = await _httpClient.GetAsync("api/shop");

            if (response.IsSuccessStatusCode)
            {
                var orders = await response.Content.ReadFromJsonAsync<List<ShopOrderModel>>();
                Console.WriteLine($"✓ 成功取得 {orders?.Count ?? 0} 筆訂單資料");
                return orders;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"✗ 取得訂單失敗! 狀態碼: {response.StatusCode}");
                Console.WriteLine($"錯誤訊息: {errorContent}");
                return null;
            }
        }

        /// <summary>
        /// 建立訂單（下單）
        /// </summary>
        /// <param name="stuId">學生編號</param>
        /// <param name="scheduleId">課程排程編號</param>
        /// <returns>是否成功</returns>
        public async Task<bool> CreateOrderAsync(Guid stuId, Guid scheduleId)
        {
            Console.WriteLine($"呼叫 API: POST {_httpClient.BaseAddress}api/shop");

            var request = new CreateOrderRequest
            {
                StuId = stuId,
                ScheduleId = scheduleId
            };

            Console.WriteLine($"學生編號: {stuId}");
            Console.WriteLine($"課程編號: {scheduleId}");

            var response = await _httpClient.PostAsJsonAsync("api/shop", request);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("✓ 下單成功!");
                return true;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"✗ 下單失敗! 狀態碼: {response.StatusCode}");
                Console.WriteLine($"錯誤訊息: {errorContent}");
                return false;
            }
        }

        /// <summary>
        /// 刪除訂單（退選課程）
        /// </summary>
        /// <param name="studentScheduleId">學生課程排程編號</param>
        /// <returns>是否成功</returns>
        public async Task<bool> DeleteOrderAsync(Guid studentScheduleId)
        {
            Console.WriteLine($"呼叫 API: DELETE {_httpClient.BaseAddress}api/shop/{studentScheduleId}");
            Console.WriteLine($"訂單編號: {studentScheduleId}");

            var response = await _httpClient.DeleteAsync($"api/shop/{studentScheduleId}");

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("✓ 刪除訂單成功!");
                return true;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"✗ 刪除訂單失敗! 狀態碼: {response.StatusCode}");
                Console.WriteLine($"錯誤訊息: {errorContent}");
                return false;
            }
        }
    }
}

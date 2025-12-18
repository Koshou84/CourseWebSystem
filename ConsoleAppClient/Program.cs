using ConsoleAppClient.ApiClients;

namespace ConsoleAppClient
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== API 呼叫測試 ===\n");

            // 建立共用的 HttpClient（整個程式只建立一次）
            using var httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7218/")
            };

            try
            {
                // 測試 1: 登入 API
                Console.WriteLine("【測試 1: 登入 API】");
                var authApi = new AuthApiClient(httpClient);
                var loginResponse = await authApi.LoginAsync("User20240102@email.com", "123456");

                if (loginResponse != null)
                {
                    Console.WriteLine($"Token: {loginResponse.Token}");
                    Console.WriteLine($"使用者: {loginResponse.Username}");

                    // 登入成功後，可以設定 Token 給後續 API 使用
                    httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResponse.Token);
                }

                Console.WriteLine("\n=================================\n");

                #region 測試 2: 取得課程 API

                // 測試 2: 取得課程 API
                Console.WriteLine("【測試 2: 取得課程清單 API】");
                var courseApi = new CourseScheduleApiClient(httpClient);
                var courses = await courseApi.GetCoursesAsync();

                if (courses != null && courses.Count > 0)
                {
                    Console.WriteLine($"\n共取得 {courses.Count} 筆課程:");
                    foreach (var course in courses)
                    {
                        Console.WriteLine($"  - {course.Code}: {course.Name}");
                        Console.WriteLine($"    講師: {course.TeacherName}");
                        Console.WriteLine($"    時間: {course.Sdate} ~ {course.Edate}");
                        Console.WriteLine($"    地點: {course.Location}");
                        Console.WriteLine();
                    }
                }

                Console.WriteLine("\n=================================\n");

                #endregion

                #region 測試 3: 取得課程訂單 API

                // 測試 3: 取得課程訂單 API
                Console.WriteLine("【測試 3: 取得課程訂單 API】");
                var shopApi = new ShopApiClient(httpClient);
                var orders = await shopApi.GetOrdersAsync();

                if (orders != null && orders.Count > 0)
                {
                    Console.WriteLine($"\n共取得 {orders.Count} 筆訂單:");
                    foreach (var order in orders)
                    {
                        Console.WriteLine($"  - 訂單編號: {order.Id}");
                        Console.WriteLine($"    課程: {order.CourseName}");
                        Console.WriteLine($"    講師: {order.TeacherName}");
                        Console.WriteLine($"    日期: {order.CourseStartDate} ~ {order.CourseEndDate}");
                        Console.WriteLine($"    時間: {order.Times}");
                        Console.WriteLine();
                    }
                }

                Console.WriteLine("\n=================================\n");

                #endregion

                #region 測試 4: 下單 API

                // 測試 4: 下單 API
                Console.WriteLine("【測試 4: 下單 API】");

                // 這裡需要提供學生ID+課程排程ID，請根據實際情況修改
                Guid stuId = Guid.Parse("95E0B3BF-DB94-4515-83F5-82887CD18A93");
                Guid courseScheduleId = Guid.Parse("2F632057-B75D-470C-A489-C079C51F2621");

                var createOrderSuccess = await shopApi.CreateOrderAsync(stuId, courseScheduleId);

                if (createOrderSuccess)
                {
                    Console.WriteLine("✓ 課程訂單建立完成!");
                }


                Console.WriteLine("\n=================================\n");

                #endregion

                #region 測試 5: 刪除訂單 API

                // 測試 5: 刪除訂單 API
                Console.WriteLine("【測試 5: 刪除訂單 API】");

                // 使用從測試 3 取得的第一筆訂單來刪除
            
                bool deleteSuccess = await shopApi.DeleteOrderAsync(Guid.Parse("2AC9973B-505B-43E4-A2C8-E3C086AA468E"));

                if (deleteSuccess)
                {
                    Console.WriteLine("✓ 訂單已成功刪除!");
                }


                Console.WriteLine("\n=================================\n");

                #endregion
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"✗ HTTP 請求錯誤: {ex.Message}");
                Console.WriteLine("提示: 請確認 WebApi 專案是否已啟動");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ 發生錯誤: {ex.Message}");
            }



            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadKey();
        }
    }
}

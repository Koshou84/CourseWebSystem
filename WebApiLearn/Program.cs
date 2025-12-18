
using CourseDataLibrary.EntityModels;
using CourseDataLibrary.Models;
using CourseLibrary.Interface;
using CourseLibrary.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using WebApiLearn.Middlewares;
using WebApiLearn.Models;

namespace WebApiLearn
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // 設定全域 JSON 格式作為資料交換格式
            //builder.Services.AddControllers();

            builder.Services.AddControllers(options =>
            {
                // 只接受 JSON 格式
                options.RespectBrowserAcceptHeader = false; // 忽略瀏覽器的 Accept header
                options.ReturnHttpNotAcceptable = true; // 如果請求不支援的格式，回傳 406
            })
            .AddJsonOptions(options =>
            {
                // JSON 序列化設定
                options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase; // 使用 camelCase 命名（開頭小寫）
                options.JsonSerializerOptions.WriteIndented = true; // 格式化 JSON 輸出（美化）
                options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping; // 支援中文字元不轉義
                options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull; // 忽略 null 值
            });

            /*
             支援中文字元不轉義，設定後中文會直接顯示
             {
                  "id": 1,
                  "title": "C# 程式設計",
                  "author": "張三",
                  "price": 500
                }
             
            忽略 null 值，設定後屬性如果是 null 就不會出現在輸出結果中，例如 author 屬性是 null，就不會出現在結果中
            {
                "id": 1,
                "title": "C# 程式設計",
                "price": 500
                }
             
             */

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            builder.Services.AddSwaggerGen(
                options =>
                {
                    //設定 Swagger 安全性定義，讓 Swagger UI 支援 JWT Bearer Token 認證
                    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Name = "Authorization", //HTTP 標頭名稱
                        Type = SecuritySchemeType.Http, //認證類型
                        Scheme = "Bearer", //認證方案
                        BearerFormat = "JWT", //令牌格式
                        In = ParameterLocation.Header, //令牌位置
                        Description = "請輸入 JWT Token，格式：Bearer {your token}"
                    });

                    //設定 Swagger 安全性需求，指定 API 需要使用上述的安全性定義
                    //這個設定會讓 Swagger UI 在所有 API 端點上顯示「鎖頭」圖示
                    //使用者可以點擊鎖頭圖示來輸入 JWT Token
                    //輸入 Token 後，Swagger UI 會自動在所有 API 請求的 Authorization 標頭中加入 Bearer { token}
                    options.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer" //必須與上面 AddSecurityDefinition 的名稱一致
                                }
                            },
                            new string[] {} //所需的授權範圍，JWT 通常為空陣列
                        }
                    });

                }
            );


            builder.Services.AddDbContext<KhNetCourseContext>(
               options => options.UseSqlServer(builder.Configuration.GetConnectionString("KhNetCourseDB"))
               );

            builder.Services.AddScoped<ICourseScheduleService, CourseScheduleService>();
            builder.Services.AddScoped<ICourseScheduleRepository, CourseScheduleRepository>();
            builder.Services.AddScoped<IShopService, ShopService>();
            builder.Services.AddScoped<IStuCourseScheduleRepository, StuCourseScheduleRepository>();
            builder.Services.AddScoped<IJwtHelper, JwtHelper>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();





            //配置 JWT 服務
            var jwtSettings = builder.Configuration.GetSection("JwtTokenSettings");

            /*
               DefaultAuthenticateScheme: 指定當系統需要識別User時使用的認證機制
               當請求進入應用程序並需要確定「誰在發送這個請求」時，系統會使用這個方案來解析請求中的認證資料
               （在 JWT 的情況下，就是從 HTTP 請求頭中的 Authorization 字段提取並驗證 Bearer token）

               DefaultChallengeScheme: 指定當User需要登錄時使用的認證機制
               在 JWT 認證中，通常是返回 401 Unauthorized 狀態碼，並可能包含一個 WWW-Authenticate 頭，指導client端如何提供有效的憑證
            */
            builder.Services
                .AddAuthentication(
                    options =>
                    {
                        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    }
                ) //新增驗證服務
                .AddJwtBearer(
                    options =>
                    {
                        //允許在 HTTP 和 HTTPS 連接上接受 JWT 令牌，不會檢查連接是否安全(HTTPS)(通常是開發環境才會關閉)
                        options.RequireHttpsMetadata = false;

                        //jwt token 驗證參數
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true, //驗證發行者
                            ValidateAudience = true, //驗證受眾
                            ValidateLifetime = true, //驗證存活期
                            RequireExpirationTime = true,  // 明確要求JWT必須包含過期時間
                            ValidateIssuerSigningKey = true, //驗證簽名金鑰
                            ValidIssuer = jwtSettings["Issuer"],
                            ValidAudience = jwtSettings["Audience"],
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["IssuerSigningKey"])) //對稱加密金鑰
                        };

                        //建立一個新的 JwtBearerEvents 實例，用於處理 JWT 認證過程中的各種事件
                        options.Events = new JwtBearerEvents();

                        //JWT檢驗失敗的回應處理
                        options.Events.OnChallenge = context =>
                        {
                            // 當驗證失敗時，回應標頭包含 WWW-Authenticate 標頭，顯示失敗的詳細原因
                            // 生產環境中通常應該設為 false，因為這涉及安全性考量
                            options.IncludeErrorDetails = false;
                            context.HandleResponse();
                            context.Response.ContentType = "application/json";
                            context.Response.StatusCode = 401;

                            var responseContent = JsonConvert.SerializeObject(new { errorMessage = "invalid token" });

                            return context.Response.WriteAsync(responseContent);
                        };

                    }
                ); //使用 JWT 進行驗證




            var app = builder.Build();

            //設定允許跨來源請求 (CORS) 的政策
            app.UseCors(builder => builder
               .AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader());

            //// 設定 CORS 政策 - 限制特定來源、方法、標頭
            //app.UseCors(policy => policy
            //        .WithOrigins(
            //            "http://localhost:5500",           
            //            "http://127.0.0.1:5500",           
            //            "https://localhost:5500"           
            //        )
            //        .WithMethods("GET", "POST", "PUT", "DELETE")  // 只允許這些 HTTP 方法
            //        .WithHeaders("Content-Type", "Authorization") // 只允許這些標頭
            //    );                          


            // 註冊全域例外處理中介軟體 (必須放在最前面)
            app.UseMiddleware<GlobalExceptionMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication(); //啟用驗證中介軟體
            app.UseAuthorization(); //啟用授權中介軟體

            //啟用屬性路由
            app.MapControllers();

            app.Run();
        }
    }
}

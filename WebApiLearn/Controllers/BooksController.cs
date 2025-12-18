using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiLearn.Models;

namespace WebApiLearn.Controllers
{
    //http://localhost:5000/api/Books
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")] // 明確指定只產生JSON格式的輸出
    public class BooksController : ControllerBase
    {
        // 使用靜態 List 作為資料來源
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "C# 程式設計", Author = "李巧雯", Price = 500 },
            new Book { Id = 2, Title = "ASP.NET Core 實戰", Author = "王奔馳", Price = 600 },
            new Book { Id = 3, Title = "Entity Framework 深入淺出", Author = "林立方", Price = 550 }
        };

        // GET: api/Books
        /// <summary>
        /// 取得所有書籍
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Book>))] //API方法聲明明確的回應類型
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            // 模擬非同步操作
            await Task.Delay(1);
            return Ok(_books);
        }

        // GET: api/Books/5
        /// <summary>
        /// 根據 ID 取得單一書籍
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Book))]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            // 模擬非同步操作
            await Task.Delay(1);

            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound(new { message = $"找不到 ID 為 {id} 的書籍" });
            }

            return Ok(book);
        }

        // POST: api/Books
        /// <summary>
        /// 新增書籍
        /// </summary>
        [HttpPost]
        [Consumes("application/json")] // 指定只接受JSON格式的輸入
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Book))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Book>> CreateBook([FromBody] Book book)
        {
            if (book == null)
            {
                return BadRequest(new { message = "書籍資料不可為空" });
            }

            // 模擬非同步操作
            await Task.Delay(1);

            // 自動產生 ID
            book.Id = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;

            _books.Add(book);

            // 回傳 201 Created 狀態碼，並包含新資源的位置
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
            // return Ok(nameof(GetBook), new { id = book.Id }, book);
        }

        // PUT: api/Books/5
        /// <summary>
        /// 更新書籍資訊（完整更新）
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] Book book)
        {
            if (book == null)
            {
                return BadRequest(new { message = "書籍資料不可為空" });
            }

            if (id != book.Id)
            {
                return BadRequest(new { message = "URL 中的 ID 與書籍資料中的 ID 不符" });
            }

            // 模擬非同步操作
            await Task.Delay(1);

            var existingBook = _books.FirstOrDefault(b => b.Id == id);

            if (existingBook == null)
            {
                return NotFound(new { message = $"找不到 ID 為 {id} 的書籍" });
            }

            // 更新書籍資訊
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;

            return Ok(new { message = "書籍更新成功", data = existingBook });
        }

        // DELETE: api/Books/5
        /// <summary>
        /// 刪除書籍
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            // 模擬非同步操作
            await Task.Delay(1);

            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound(new { message = $"找不到 ID 為 {id} 的書籍" });
            }

            _books.Remove(book);

            return Ok(new { message = "書籍刪除成功", data = book });
        }

        // GET: api/Books/search?keyword=asp
        /// <summary>
        /// 搜尋書籍（根據書名或作者）
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Book>))]
        public async Task<ActionResult<IEnumerable<Book>>> SearchBooks([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "搜尋關鍵字不可為空" });//400 Bad Request
            }

            // 模擬非同步操作
            await Task.Delay(1);

            var results = _books.Where(b =>
                b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (!results.Any())
            {
                return NotFound(new { message = "找不到符合的書籍" });
            }

            return Ok(results);
        }
    }
}

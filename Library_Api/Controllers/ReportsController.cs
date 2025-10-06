using Library_Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Api.Controllers
{


    [ApiController]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly LibraryContext _db;
        public ReportsController(LibraryContext db) => _db = db;


        [HttpGet("top-borrowed")]
        public async Task<IActionResult> TopBorrowed()
        {
            var res = await _db.BorrowRecords
            .GroupBy(br => new { br.BookId, br.Book.Title })
            .Select(g => new { g.Key.BookId, g.Key.Title, TimesBorrowed = g.Count() })
            .OrderByDescending(x => x.TimesBorrowed)
            .Take(5)
            .ToListAsync();


            return Ok(res);
        }


        [HttpGet("overdue")]
        public async Task<IActionResult> Overdue()
        {
            var cutoff = DateTime.UtcNow.AddDays(-14);
            var q = await _db.BorrowRecords
            .Where(br => !br.IsReturned && br.BorrowDate < cutoff)
            .Include(br => br.Book)
            .Include(br => br.Member)
            .Select(br => new {
                br.BorrowId,
                br.BorrowDate,
                DueDate = br.BorrowDate.AddDays(14),
                Member = new { br.Member.MemberId, br.Member.Name, br.Member.Email },
                Book = new { br.Book.BookId, br.Book.Title }
            }).ToListAsync();


            return Ok(q);
        }
    }
}

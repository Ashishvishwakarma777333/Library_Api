using Library_Api.Data;
using Library_Api.Dtos;
using Library_Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Api.Controllers
{


    [ApiController]
    [Route("api")]
    [Authorize]
    public class BorrowController : ControllerBase
    {
        private readonly LibraryContext _db;
        public BorrowController(LibraryContext db) => _db = db;


        [HttpPost("borrow")]
        public async Task<IActionResult> Borrow(BorrowDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);


            var member = await _db.Members.FindAsync(dto.MemberId);
            if (member == null) return NotFound(new { message = "Member not found." });


            var book = await _db.Books.FindAsync(dto.BookId);
            if (book == null) return NotFound(new { message = "Book not found." });


            if (book.AvailableCopies <= 0) return BadRequest(new { message = "No copies available." });


            var borrow = new BorrowRecord { MemberId = dto.MemberId, BookId = dto.BookId };
            book.AvailableCopies -= 1;


            _db.BorrowRecords.Add(borrow);
            await _db.SaveChangesAsync();


            return Ok(borrow);
        }


        [HttpPost("return")]
        public async Task<IActionResult> Return(ReturnDto dto)
        {
            var record = await _db.BorrowRecords.Include(br => br.Book).FirstOrDefaultAsync(br => br.BorrowId == dto.BorrowId);
            if (record == null) return NotFound(new { message = "Borrow record not found." });
            if (record.IsReturned) return BadRequest(new { message = "Already returned." });


            record.IsReturned = true;
            record.ReturnDate = DateTime.UtcNow;
            record.Book.AvailableCopies += 1;


            await _db.SaveChangesAsync();
            return Ok(record);
        }


        [HttpGet("member/{memberId:int}/books")]
        public async Task<IActionResult> GetBooksBorrowedByMember(int memberId)
        {
            var list = await _db.BorrowRecords
            .Where(br => br.MemberId == memberId && !br.IsReturned)
            .Include(br => br.Book)
            .Select(br => new { br.BorrowId, br.Book.BookId, br.Book.Title, br.BorrowDate })
            .ToListAsync();


            return Ok(list);
        }
    }
}

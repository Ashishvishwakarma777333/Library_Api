using Library_Api.Data;
using Library_Api.Dtos;
using Library_Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Api.Controllers
{


    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly LibraryContext _db;
        public MembersController(LibraryContext db) => _db = db;


        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _db.Members.AnyAsync(m => m.Email == dto.Email))
                return Conflict(new { message = "Email already registered." });


            var member = new Member { Name = dto.Name, Email = dto.Email, Phone = dto.Phone };
            _db.Members.Add(member);
            await _db.SaveChangesAsync();
            return CreatedAtAction(null, new { id = member.MemberId }, member);
        }
    }
}

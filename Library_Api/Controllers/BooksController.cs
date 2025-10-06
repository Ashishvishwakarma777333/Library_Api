

using Library_Api.Data;
using Library_Api.Dtos;
using Library_Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _db;


    public BooksController(LibraryContext db) => _db = db;


    [HttpPost]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);


        if (await _db.Books.AnyAsync(b => b.ISBN == dto.ISBN))
            return Conflict(new { message = "ISBN must be unique." });


        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            ISBN = dto.ISBN,
            PublishedYear = dto.PublishedYear,
            AvailableCopies = dto.AvailableCopies
        };


        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = book.BookId }, book);
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _db.Books
        .Select(b => new {
            b.BookId,
            b.Title,
            b.Author,
            b.ISBN,
            b.PublishedYear,
            b.AvailableCopies,
            IsAvailable = b.AvailableCopies > 0
        })
        .ToListAsync();


        return Ok(books);
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();
        return Ok(book);
    }
}
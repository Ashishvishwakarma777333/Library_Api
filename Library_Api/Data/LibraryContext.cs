using Library_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Api.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> opts) : base(opts) { }


        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
            .HasIndex(b => b.ISBN)
            .IsUnique();


            modelBuilder.Entity<Member>()
            .HasIndex(m => m.Email)
            .IsUnique();


            modelBuilder.Entity<BorrowRecord>()
            .HasOne(br => br.Member).WithMany()
            .HasForeignKey(br => br.MemberId);


            modelBuilder.Entity<BorrowRecord>()
            .HasOne(br => br.Book).WithMany()
            .HasForeignKey(br => br.BookId);
        }
    }
}
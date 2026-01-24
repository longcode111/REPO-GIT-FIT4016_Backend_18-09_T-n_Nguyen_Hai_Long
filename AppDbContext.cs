using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using LibraryWeb.Models;

public class AppDbContext : DbContext {
    public DbSet<Book> books { get; set; }
    public DbSet<Borrowing> borrowings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        optionsBuilder.UseSqlite("Data Source=LibraryManagement.db")
                      // Dòng này để tắt hẳn lỗi PendingModelChangesWarning
                      .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Book>().HasIndex(b => b.isbn).IsUnique();
        modelBuilder.Entity<Borrowing>().HasIndex(br => br.borrower_email).IsUnique();

        var staticDate = new DateTime(2026, 1, 1);

        // Seed 12 Books
        for (int i = 1; i <= 12; i++) {
            modelBuilder.Entity<Book>().HasData(new Book { 
                id = i, isbn = "ISBN" + i, title = "Book " + i, author = "Author " + i, 
                category = "IT", total_copies = 10, available_copies = 8,
                created_at = staticDate, updated_at = staticDate
            });
        }

        // Seed 25 Borrowings
        for (int i = 1; i <= 25; i++) {
            modelBuilder.Entity<Borrowing>().HasData(new Borrowing { 
                id = i, book_id = (i % 12) + 1, borrower_name = "Student " + i, 
                borrower_phone = "09123" + i.ToString("D5"), borrower_email = "s" + i + "@edu.vn", 
                borrow_date = staticDate, due_date = staticDate.AddDays(14), status = "Borrowed",
                created_at = staticDate, updated_at = staticDate
            });
        }
    }
}
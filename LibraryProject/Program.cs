using LibraryProject.Data;
using LibraryProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new LibraryDbContextFactory().CreateDbContext(args);

            #region Create and Seed Database
            // Ensure database is created
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // ----------------------------
            // 1️ Add Multiple Authors
            // ----------------------------
            var authors = new List<Author>
            {
                new Author("Robert C. Martin", DateOnly.Parse("1952-12-05")),
                new Author("Andrew Troelsen", DateOnly.Parse("1971-05-15")),
                new Author("Martin Fowler", DateOnly.Parse("1963-12-18")),
                new Author("Jon Skeet", DateOnly.Parse("1976-10-23"))
            };
            context.Authors.AddRange(authors);
            context.SaveChanges();

            //----------------------------
            //2️ Add Multiple Books
            //----------------------------
            var books = new List<Book>
            {
                new Book("Clean Code", "CC1", authors[0] ),
                new Book("Clean Architecture", "CA1", authors[0] ),
                new Book("Pro C# 10 with .NET 6", "PROC#1", authors[1] ),
                new Book("Refactoring", "REF1", authors[2] ),
                new Book("C# in Depth", "C#ID", authors[3] )
            };
            context.Books.AddRange(books);
            context.SaveChanges();

            // ----------------------------
            // 3️ Add Multiple Borrowers
            // ----------------------------
            var borrowers = new List<Borrower>
            {
                new Borrower("Youssef", DateOnly.FromDateTime(DateTime.Now.AddDays(-124))),
                new Borrower("Omar", DateOnly.FromDateTime(DateTime.Now.AddDays(-50))),
                new Borrower("Ali", DateOnly.FromDateTime(DateTime.Now.AddDays(-30))),
                new Borrower("Hassan", DateOnly.FromDateTime(DateTime.Now.AddDays(-15)))
            };
            context.Borrowers.AddRange(borrowers);
            context.SaveChanges();

            // ----------------------------
            // 4️ Loan Books to Borrowers
            // ----------------------------
            var loans = new List<Loan>
            {
                new Loan { BookId = books[0].Id, BorrowerId = borrowers[0].Id, LoanDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-3)) , ReturnDate = DateOnly.FromDateTime(DateTime.Now).AddDays(14)},
                new Loan { BookId = books[1].Id, BorrowerId = borrowers[1].Id, LoanDate = DateOnly.FromDateTime(DateTime.Now) , ReturnDate = DateOnly.FromDateTime(DateTime.Now).AddDays(14)},
                new Loan { BookId = books[2].Id, BorrowerId = borrowers[2].Id, LoanDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-1)) , ReturnDate = DateOnly.FromDateTime(DateTime.Now).AddDays(14)},
                new Loan { BookId = books[3].Id, BorrowerId = borrowers[0].Id, LoanDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-12)) , ReturnDate = DateOnly.FromDateTime(DateTime.Now).AddDays(14)},
                new Loan { BookId = books[4].Id, BorrowerId = borrowers[3].Id, LoanDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-5)) , ReturnDate = DateOnly.FromDateTime(DateTime.Now).AddDays(14)},
            };
            context.Loans.AddRange(loans);
            context.SaveChanges();
            #endregion



            // ----------------------------
            // 5️ Complex CRUD Operations
            // ----------------------------
            #region Update
            // a) Update all books by "Robert C. Martin" to add " - Revised Edition" in title
            var robertBooks = context.Books
                .Where(b => b.Author.Name == "Robert C. Martin")
                .ToList();

            robertBooks.ForEach(b => b.Title += " - Revised Edition");
            context.SaveChanges();

            foreach (var book in context.Books.Where(b => b.Author.Name == "Robert C. Martin").ToList())
            {

                Console.WriteLine(book.Title);
            }
            #endregion

            #region Read & Query
            // b) Query: Get all borrowers who have borrowed books by "Martin Fowler"
            var fowlerBorrowers = context.Loans
                .Include(l => l.Book)
                .Include(l => l.Borrower)
                .Where(l => l.Book.Author.Name == "Martin Fowler")
                .Select(l => l.Borrower.Name)
                .Distinct()
                .ToList();

            Console.WriteLine("Borrowers who borrowed Martin Fowler books:");
            fowlerBorrowers.ForEach(Console.WriteLine);
            #endregion


            #region Delete
            // c) Delete all loans older than today - example cleanup
            var oldLoans = context.Loans
                .Where(l => l.LoanDate < DateOnly.FromDateTime(DateTime.Now))
                .ToList();
            context.Loans.RemoveRange(oldLoans);
            context.SaveChanges();


            // d) Delete an author and cascade delete their books
            var authorToDelete = context.Authors.FirstOrDefault(a => a.Name == "Andrew Troelsen");
            if (authorToDelete != null)
            {
                context.Authors.Remove(authorToDelete);
                context.SaveChanges();
            }


            //show remaining books and their authors and borrowers after deletion

            var booksWithDetails = context.Books
                .Include(b => b.Author)
                .Include(b => b.Borrowers)
                .ToList();

            foreach (var b in booksWithDetails)
            {
                Console.WriteLine($"{b.Title} by {b.Author.Name}, Borrowers: {string.Join(", ", b.Borrowers.Select(br => br.Name))}");
            }

            #endregion
        }
    }
}

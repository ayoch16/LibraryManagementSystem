using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Configurations;

namespace LibraryManagementSystem.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Fine> Fines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply Configurations
            modelBuilder.ApplyConfiguration(new BookConfig());
            modelBuilder.ApplyConfiguration(new CategoryConfig());
            modelBuilder.ApplyConfiguration(new AuthorConfig());
            modelBuilder.ApplyConfiguration(new MemberConfig());
            modelBuilder.ApplyConfiguration(new LoanConfig());
            modelBuilder.ApplyConfiguration(new FineConfig());

            // 🔹 Data Seeding

            // Authors
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "Ahmed", LastName = "Ali", DateOfBirth = new DateTime(1975, 3, 15) },
                new Author { Id = 2, FirstName = "Sara", LastName = "Hassan", DateOfBirth = new DateTime(1980, 7, 22) },
                new Author { Id = 3, FirstName = "Omar", LastName = "Khaled", DateOfBirth = new DateTime(1990, 11, 5) },
                new Author { Id = 4, FirstName = "Mona", LastName = "Gaber", DateOfBirth = new DateTime(1985, 4, 9) },
                new Author { Id = 5, FirstName = "Khaled", LastName = "Nasser", DateOfBirth = new DateTime(1978, 12, 1) },
                new Author { Id = 6, FirstName = "Layla", LastName = "Tawfik", DateOfBirth = new DateTime(1992, 8, 17) }
            );

            // Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Title = "Romance", Description = "Books about love and relationships." },
                new Category { Id = 2, Title = "History", Description = "Books covering historical events and figures." },
                new Category { Id = 3, Title = "Travel", Description = "Books about journeys, places, and cultures." },
                new Category { Id = 4, Title = "Cooking", Description = "Recipe books and culinary guides." },
                new Category { Id = 5, Title = "Health & Fitness", Description = "Books on wellness, exercise, and healthy living." },
                new Category { Id = 6, Title = "Art", Description = "Books exploring visual arts, design, and creativity." },
                new Category { Id = 7, Title = "Programming", Description = "Books about coding, software development, and computer science." }
            );

            // Books
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Love Across the Nile", Price = 180.00m, AvailableCopies = 6, TotalCopies = 6, PublicationYear = 2021, AuthorId = 2, CategoryId = 1 },
                new Book { Id = 2, Title = "Cairo Hearts", Price = 150.00m, AvailableCopies = 5, TotalCopies = 5, PublicationYear = 2019, AuthorId = 4, CategoryId = 1 },
                new Book { Id = 3, Title = "Modern Egypt: A Political History", Price = 340.00m, AvailableCopies = 6, TotalCopies = 6, PublicationYear = 2021, AuthorId = 6, CategoryId = 2 },
                new Book { Id = 4, Title = "Egyptian Kitchen Classics", Price = 180.00m, AvailableCopies = 5, TotalCopies = 5, PublicationYear = 2019, AuthorId = 4, CategoryId = 4 },
                new Book { Id = 5, Title = "Spices of the Middle East", Price = 200.00m, AvailableCopies = 6, TotalCopies = 6, PublicationYear = 2021, AuthorId = 3, CategoryId = 4 },
                new Book { Id = 6, Title = "C# Fundamentals", Price = 320.00m, AvailableCopies = 6, TotalCopies = 6, PublicationYear = 2021, AuthorId = 5, CategoryId = 7 },
                new Book { Id = 7, Title = "Mastering .NET", Price = 450.00m, AvailableCopies = 5, TotalCopies = 5, PublicationYear = 2023, AuthorId = 4, CategoryId = 7 },
                new Book { Id = 8, Title = "Data Structures in Java", Price = 350.00m, AvailableCopies = 6, TotalCopies = 6, PublicationYear = 2022, AuthorId = 2, CategoryId = 7 },
                new Book { Id = 9, Title = "Algorithms Explained", Price = 400.00m, AvailableCopies = 5, TotalCopies = 5, PublicationYear = 2024, AuthorId = 3, CategoryId = 7 }
            );

            // Members
            modelBuilder.Entity<Member>().HasData(
                new Member { Id = 1, Name = "Ali Hassan", Email = "ali.hassan@example.com", PhoneNumber = "01015551111", Address = "12 Nile St, Cairo", MembershipDate = new DateTime(2023, 1, 15), Status = MemberStatus.Active },
                new Member { Id = 2, Name = "Sara Mahmoud", Email = "sara.mahmoud@example.com", PhoneNumber = "01025552222", Address = "45 Zamalek, Cairo", MembershipDate = new DateTime(2023, 3, 10), Status = MemberStatus.Active },
                new Member { Id = 3, Name = "Omar Youssef", Email = "omar.youssef@example.com", PhoneNumber = "01035553333", Address = "89 Downtown, Alexandria", MembershipDate = new DateTime(2023, 6, 5), Status = MemberStatus.Suspended },
                new Member { Id = 4, Name = "Mona Said", Email = "mona.said@example.com", PhoneNumber = "01045554444", Address = "22 Garden City, Cairo", MembershipDate = new DateTime(2024, 2, 18), Status = MemberStatus.Active },
                new Member { Id = 5, Name = "Khaled Nabil", Email = "khaled.nabil@example.com", PhoneNumber = "01055555555", Address = "77 El-Maadi, Cairo", MembershipDate = new DateTime(2024, 9, 1), Status = MemberStatus.Suspended }
               
            );
        }
    }
}

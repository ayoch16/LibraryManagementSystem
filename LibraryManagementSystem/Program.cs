using System;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer("Server=.;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;");

           
            using var context = new LibraryContext(optionsBuilder.Options);

            Console.WriteLine(" Connected to Database Successfully!");
            Console.ReadKey();
        }
    }
}

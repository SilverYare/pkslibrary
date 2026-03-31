using System;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class LibraryContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=library.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Book configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ISBN).HasMaxLength(20);
            entity.Property(e => e.PublishYear).IsRequired();
            entity.Property(e => e.QuantityInStock).IsRequired().HasDefaultValue(1);
            
            entity.HasMany(e => e.Authors)
                .WithMany(e => e.Books);
            
            entity.HasMany(e => e.Genres)
                .WithMany(e => e.Books);
        });

        // Author configuration
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.BirthDate).IsRequired();
        });

        // Genre configuration
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // Seed data
        // SeedData(modelBuilder);
    }

    // private void SeedData(ModelBuilder modelBuilder)
    // {
    //     var authors = new[]
    //     {
    //         new Author { Id = 1, FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" },
    //         new Author { Id = 2, FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Country = "Россия" }
    //     };

    //     var genres = new[]
    //     {
    //         new Genre { Id = 1, Name = "Роман", Description = "Художественное произведение большого объема" },
    //         new Genre { Id = 2, Name = "Детектив", Description = "Жанр о расследовании преступлений" }
    //     };

    //     var books = new[]
    //     {
    //         new Book { Id = 1, Title = "Война и мир", AuthorId = 1, GenreId = 1, PublishYear = 1869, ISBN = "978-5-17-135893-4", QuantityInStock = 5 },
    //         new Book { Id = 2, Title = "Преступление и наказание", AuthorId = 2, GenreId = 1, PublishYear = 1866, ISBN = "978-5-04-116621-8", QuantityInStock = 3 }
    //     };

    //     modelBuilder.Entity<Author>().HasData(authors);
    //     modelBuilder.Entity<Genre>().HasData(genres);
    //     modelBuilder.Entity<Book>().HasData(books);
    // }
}
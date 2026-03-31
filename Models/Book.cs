using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublishYear { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
    
    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
    
    public string AuthorsString => string.Join(", ", Authors.Select(a => a.FullName));
    public string GenresString => string.Join(", ", Genres.Select(g => g.Name));
}
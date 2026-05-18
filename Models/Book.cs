using System;
using System.Collections.Generic;

namespace SutoD_BooksWebApi.Models;

public partial class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public DateTime PublishDate { get; set; }

    public int AuthorsId { get; set; }

    public int CategoryId { get; set; }

    public virtual Author Authors { get; set; } = null!;

    public virtual Category Category { get; set; } = null!;
}

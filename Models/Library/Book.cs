using System;
using System.Collections.Generic;

namespace LinqModule.Models.Library;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int AuthorId { get; set; }

    public short Year { get; set; }

    public decimal Price { get; set; }

    public string Genre { get; set; } = null!;
}

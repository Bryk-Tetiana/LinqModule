using System;
using System.Collections.Generic;

namespace LinqModule.Models.Library;

public partial class Author
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Country { get; set; } = null!;
}

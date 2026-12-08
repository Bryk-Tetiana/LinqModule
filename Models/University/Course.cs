using System;
using System.Collections.Generic;

namespace LinqModule.Models.University;

public partial class Course
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public short Credits { get; set; }

    public string Teacher { get; set; } = null!;
}

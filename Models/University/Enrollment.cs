using System;
using System.Collections.Generic;

namespace LinqModule.Models.University;

public partial class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public short? Grade { get; set; }
}

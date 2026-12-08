using System;
using System.Collections.Generic;

namespace LinqModule.Models.University;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string GroupName { get; set; } = null!;
}

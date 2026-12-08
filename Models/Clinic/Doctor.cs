using System;
using System.Collections.Generic;

namespace LinqModule.Models.Clinic;

public partial class Doctor
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Specialty { get; set; } = null!;
}

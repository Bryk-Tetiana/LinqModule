using System;
using System.Collections.Generic;

namespace LinqModule.Models.Clinic;

public partial class Patient
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public short BirthYear { get; set; }
}

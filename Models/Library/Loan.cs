using System;
using System.Collections.Generic;

namespace LinqModule.Models.Library;

public partial class Loan
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public string Reader { get; set; } = null!;

    public DateOnly LoanDate { get; set; }

    public DateOnly? ReturnDate { get; set; }
}

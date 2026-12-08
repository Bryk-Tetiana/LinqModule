using System;
using System.Collections.Generic;

namespace LinqModule.Models.OnlineShop;

public partial class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }
}

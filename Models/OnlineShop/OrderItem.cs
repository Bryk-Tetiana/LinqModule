using System;
using System.Collections.Generic;

namespace LinqModule.Models.OnlineShop;

public partial class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Qty { get; set; }
}

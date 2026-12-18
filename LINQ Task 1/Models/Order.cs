using System;
using System.Collections.Generic;

namespace LINQ_Task_1.Models;

public partial class Order
{
    public int Id { get; set; }

    public string OrderStatus { get; set; } = null!;

    public int? CustomerId { get; set; }

    public DateTime? OrderDate { get; set; }

    public virtual Customer? Customer { get; set; }
}

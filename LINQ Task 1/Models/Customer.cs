using System;
using System.Collections.Generic;

namespace LINQ_Task_1.Models;

public partial class Customer
{
    public int Id { get; set; }

    public string FName { get; set; } = null!;

    public string? LName { get; set; }

    public string? Phone { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

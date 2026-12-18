using System;
using System.Collections.Generic;

namespace LINQ_Task_1.Models;

public partial class CategoryLog
{
    public int Id { get; set; }

    public string? Message { get; set; }

    public DateTime? Date { get; set; }
}

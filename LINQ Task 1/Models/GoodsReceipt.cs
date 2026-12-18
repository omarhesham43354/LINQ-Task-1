using System;
using System.Collections.Generic;

namespace LINQ_Task_1.Models;

public partial class GoodsReceipt
{
    public int ReceiptId { get; set; }

    public int OrderId { get; set; }

    public bool FullReceipt { get; set; }

    public DateOnly ReceiptDate { get; set; }

    public string? Note { get; set; }
}

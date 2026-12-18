using System;
using System.Collections.Generic;

namespace LINQ_Task_1.Models;

public partial class InvoiceReceipt
{
    public int ReceiptId { get; set; }

    public int OrderId { get; set; }

    public bool IsLate { get; set; }

    public DateOnly ReceiptDate { get; set; }

    public string? Note { get; set; }
}

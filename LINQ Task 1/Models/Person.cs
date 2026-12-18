using System;
using System.Collections.Generic;

namespace LINQ_Task_1.Models;

public partial class Person
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Phone { get; set; }

    public DateTime? Dob { get; set; }
}

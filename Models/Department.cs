using System;
using System.Collections.Generic;

namespace DbFirstApproach.Models;

public partial class Department
{
    public int Id { get; set; }

    public string Deptname { get; set; } = null!;

    public string Role { get; set; } = null!;

    public decimal Salary { get; set; }
}

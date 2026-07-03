using System;
using System.Collections.Generic;

namespace DbFirstApproach.Models;

public partial class Userinfo
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Role { get; set; }

    public string? Gender { get; set; }

    public int? Age { get; set; }
}
